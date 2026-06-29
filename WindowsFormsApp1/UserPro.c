﻿// 가평 양주 병영시설 E지역 - 현승 - 10.4Touch 

#include "UserPro.h"
#include "PointSc.h"
#include "Keypad.h"

extern HANDLE g_hTitle;
extern struct tm* g_pCurrTime;

HANDLE s_hTitle;
HANDLE s_hTitle2;
HANDLE s_hTitle3;
HANDLE s_hTitle4;
HANDLE s_hTitle5;
HANDLE s_hTitle6;
HANDLE s_hTitle7;
HANDLE s_hTitle8;
HANDLE s_hTitle9;
HANDLE s_hTitle10;


// 프로그램에 필요한 초기화 과정 넣기
void InitUser( void)
{  
	PASS_SW( nAD_1F_FCU_VALVE_VAL_1			 , nSW_1F_FCU_VALVE_VAL_1, 0, 0 );	// 1층 A동 냉/난방 밸브 온도 설정값 
	PASS_SW( nAD_2F_FCU_VALVE_VAL_1			 , nSW_2F_FCU_VALVE_VAL_1, 0, 0 );	// 2층 A동 냉/난방 밸브 온도 설정값 
	PASS_SW( nAD_3F_FCU_VALVE_VAL_1			 , nSW_3F_FCU_VALVE_VAL_1, 0, 0 );	// 3층 A동 냉/난방 밸브 온도 설정값 
	PASS_SW( nAD_4F_FCU_VALVE_VAL_1			 , nSW_4F_FCU_VALVE_VAL_1, 0, 0 );	// 4층 A동 냉/난방 밸브 온도 설정값 
	PASS_SW( nAD_1F_FCU_VALVE_VAL_2			 , nSW_1F_FCU_VALVE_VAL_2, 0, 0 );	// 1층 B동 냉/난방 밸브 온도 설정값 
	PASS_SW( nAD_2F_FCU_VALVE_VAL_2			 , nSW_2F_FCU_VALVE_VAL_2, 0, 0 );	// 2층 B동 냉/난방 밸브 온도 설정값 
	PASS_SW( nAD_3F_FCU_VALVE_VAL_2			 , nSW_3F_FCU_VALVE_VAL_2, 0, 0 );	// 3층 B동 냉/난방 밸브 온도 설정값 
	PASS_SW( nAD_4F_FCU_VALVE_VAL_2			 , nSW_4F_FCU_VALVE_VAL_2, 0, 0 );	// 4층 B동 냉/난방 밸브 온도 설정값 
	PASS_SW( nAD_HOT_CV_PUMP_On_VAL			 , nSW_HOT_CV_PUMP_On_VAL, 0, 0 );	//  급탕 대류펌프 기동값	
	PASS_SW( nAD_HOT_CV_PUMP_Off_VAL		 , nSW_HOT_CV_PUMP_Off_VAL, 0, 0 );	//  급탕 대류펌프 정지값
	PASS_SW( nAD_HOT_CY_PUMP_On_VAL			 , nSW_HOT_CY_PUMP_On_VAL, 0, 0 );	//  급탕 순환펌프 기동값	
	PASS_SW( nAD_HOT_CY_PUMP_Off_VAL		 , nSW_HOT_CY_PUMP_Off_VAL, 0, 0 );	//  급탕 순환펌프 정지값	
	
	PASS_SW( nAD_LOGIC_TITLE_1				 , nSW_LOGIC_TITLE_1, 0, 0 );	// 로직 페이지 1 제목 동기화

	PASS_SB( nBD_MC_FAN_SC_AUTO				 , nSB_MC_FAN_SC_AUTO				 );	 // 기계실 FAN 스케줄 자동/수동 
	PASS_SB( nBD_PW_FAN_SC_AUTO				 , nSB_PW_FAN_SC_AUTO				 );	 // 전기실 FAN 스케줄 자동/수동 
	PASS_SB( nBD_PIT_FAN_SC_AUTO			 , nSB_PIT_FAN_SC_AUTO				 );	 // PIT 배기 FAN 스케줄 자동/수동 
		
	PASS_SB( nBD_1F_FCU_SC_AUTO_1			 , nSB_1F_FCU_SC_AUTO_1		 );	 // 1층 A동 FCU 스케줄 자동/수동
	PASS_SB( nBD_1F_FCU_VALVE_AUTO_1		 , nSB_1F_FCU_VALVE_AUTO_1	 );	 // 1층 A동 FCU 밸브 온도값 제어 자동/수동
	PASS_SB( nBD_1F_FCU_SC_AUTO_2			 , nSB_1F_FCU_SC_AUTO_2		 );	 // 1층 B동 FCU 스케줄 자동/수동
	PASS_SB( nBD_1F_FCU_VALVE_AUTO_2		 , nSB_1F_FCU_VALVE_AUTO_2	 );	 // 1층 B동 FCU 밸브 온도값 제어 자동/수동
	PASS_SB( nBD_2F_FCU_SC_AUTO_1			 , nSB_2F_FCU_SC_AUTO_1		 );	 // 2층 A동 FCU 스케줄 자동/수동

	PASS_SB( nBD_2F_FCU_VALVE_AUTO_1		 , nSB_2F_FCU_VALVE_AUTO_1	 );	 // 2층 A동 FCU 밸브 온도값 제어 자동/수동
	PASS_SB( nBD_2F_FCU_SC_AUTO_2			 , nSB_2F_FCU_SC_AUTO_2		 );	 // 2층 B동 FCU 스케줄 자동/수동
	PASS_SB( nBD_2F_FCU_VALVE_AUTO_2		 , nSB_2F_FCU_VALVE_AUTO_2	 );	 // 2층 B동 FCU 밸브 온도값 제어 자동/수동
	PASS_SB( nBD_3F_FCU_SC_AUTO_1			 , nSB_3F_FCU_SC_AUTO_1		 );	 // 3층 A동 FCU 스케줄 자동/수동
	PASS_SB( nBD_3F_FCU_VALVE_AUTO_1		 , nSB_3F_FCU_VALVE_AUTO_1	 );	 // 3층 A동 FCU 밸브 온도값 제어 자동/수동
	PASS_SB( nBD_3F_FCU_SC_AUTO_2			 , nSB_3F_FCU_SC_AUTO_2		 );	 // 3층 B동 FCU 스케줄 자동/수동
	PASS_SB( nBD_3F_FCU_VALVE_AUTO_2		 , nSB_3F_FCU_VALVE_AUTO_2	 );	 // 3층 B동 FCU 밸브 온도값 제어 자동/수동
	PASS_SB( nBD_4F_FCU_SC_AUTO_1			 , nSB_4F_FCU_SC_AUTO_1		 );	 // 4층 A동 FCU 스케줄 자동/수동

	PASS_SB( nBD_4F_FCU_VALVE_AUTO_1		 , nSB_4F_FCU_VALVE_AUTO_1	 );	 // 4층 A동 FCU 밸브 온도값 제어 자동/수동
	PASS_SB( nBD_4F_FCU_SC_AUTO_2			 , nSB_4F_FCU_SC_AUTO_2		 );	 // 4층 B동 FCU 스케줄 자동/수동
	PASS_SB( nBD_4F_FCU_VALVE_AUTO_2		 , nSB_4F_FCU_VALVE_AUTO_2	 );	 // 4층 B동 FCU 밸브 온도값 제어 자동/수동
	PASS_SB( nBD_HOT_BO_SC_AUTO				 , nSB_HOT_BO_SC_AUTO		 );	 // 급탕 보일러 스케줄 자동/수동 
	PASS_SB( nBD_HOT_CV_PUMP_TEMP_AUTO		 , nSB_HOT_CV_PUMP_TEMP_AUTO	 );	 // 대류펌프 온도값 자동/수동 
	PASS_SB( nBD_HEATING_BO_SC_AUTO_1		 , nSB_HEATING_BO_SC_AUTO_1		 );	 // 난방보일러 -1 스케줄 자동/수동 
	PASS_SB( nBD_HEATING_BO_SC_AUTO_2		 , nSB_HEATING_BO_SC_AUTO_2		 );	 // 난방보일러 -2 스케줄 자동/수동 
	PASS_SB( nBD_HEATING_CY_PUMP_SC_AUTO	 , nSB_HEATING_CY_PUMP_SC_AUTO	 );	 // 난방 순환펌프  스케줄 자동/수동 

	PASS_SB( nBD_HOT_CY_PUMP_TEMP_AUTO		 , nSB_HOT_CY_PUMP_TEMP_AUTO	 );	 // 급탕 순환 펌프 온도값 자동/수동

}
void InitUserKp( void)
{
}

static void SetBottom( HANDLE hTit)
{
	/*HANDLE hBottom = CtStatic( hTit, 0, 400, 800, 80);
	SetImage( hBottom, 19);*/

	CtScrButton( hTit, 11, 55, 79, 29, g_hTitle); // 지하저수조
	
	CtScrButton( hTit, 11, 95, 79, 29, s_hTitle2);// 배수탱크 
	
	CtScrButton( hTit, 11, 134, 79, 29, s_hTitle3);// 급배기휀
													  
	CtScrButton( hTit, 11, 173, 79, 29, s_hTitle4);// FCU 시스템

	CtScrButton( hTit, 11, 213, 79, 29, s_hTitle5);// 난방밸브 시스템
													  
	CtScrButton( hTit, 11, 252, 79, 29, s_hTitle6);// 급탕 보일러
	
	CtScrButton( hTit, 11, 291, 79, 29, s_hTitle7); // 난방 보일러

	CtFunButton( hTit, 11, 480, 79, 29, RunAlarmMid); // 알람 리스트
	
	CtFunButton( hTit, 11, 520, 79, 29, RunScheduleWeek); // 스케줄
	
	CtFunButton( hTit, 11, 559, 79, 29, RunSetting); // DDC설정

}	


// LCD 관련 초기화 과정 넣기
void InitUserLcd( void)
{
////////////////////////////////////////////////////////  page -1 /////////////////////////////// 지하저수조
	
	CtColorLamp( g_hTitle,	593, 9, 44, 25,		nAI_OUTSIDE_TEMP,		rgbLAMP_BACK, rgbLAMP_TEXT); // 외기온도
	CtColorLamp( g_hTitle,	725, 9, 44, 25,		nAI_OUTSIDE_HUM,		rgbLAMP_BACK, rgbLAMP_TEXT); // 외기습도

	CtColorButton( g_hTitle, 120, 12, 120, 25, nAD_LOGIC_TITLE_1, rgbBTN_BACK, rgbBTN_TEXT); 

	CtColorLamp( g_hTitle,	517, 238, 54, 29,		nAI_WT_Lv,		rgbLAMP_BACK, rgbLAMP_TEXT); // 저수조 수위 표시 
	HANDLE hget_suwi1 = CtImageLamp( g_hTitle, 165, 295, 1, 1, nAD_WT_Lv_IMG); // 저수조 수위이미지 표시 
	SetImage( hget_suwi1, 98);
	int i;
	for( i=98; i < 107; i++)
		AddImage( hget_suwi1, i);


	CtAniLamp( g_hTitle, 329, 295, 1, 1,  nDi_WT_HI_AL,			nIMG_WT_Lv_NOMAL_AL, 1); // 고수위 경보 
 	CtAniLamp2( g_hTitle, 329, 395, 1, 1, nDi_WT_LOW_AL,		nIMG_WT_Lv_NOMAL_AL, 1); // 저수위 경보 

	CtAniLamp( g_hTitle, 655, 442, 1, 1,  nDi_BP_STA ,		nIMG_BP_STA, 3); // 부스터펌프 상태
	CtAniLamp( g_hTitle, 674, 342, 1, 1,  nDi_BP_AL,			nIMG_NOMAL_ALARM, 0); // 부스타펌프 경보


////////////////////////////////////////////////////////////page-2///////////////////////////////////////////// 배수탱크

	s_hTitle2 = SetPageLink();
	SetImage( s_hTitle2, 2);

	CtColorLamp( s_hTitle2,	593, 9, 44, 25,		nAI_OUTSIDE_TEMP,		rgbLAMP_BACK, rgbLAMP_TEXT); // 외기온도
	CtColorLamp( s_hTitle2,	725, 9, 44, 25,		nAI_OUTSIDE_HUM,		rgbLAMP_BACK, rgbLAMP_TEXT); // 외기습도

	CtAniLamp( s_hTitle2, 276, 119, 1, 1,  nDi_MC_DR_HI_AL,			nIMG_WT_Lv_NOMAL_AL, 1); // 고수위 경보
	CtAniLamp( s_hTitle2, 497, 119, 1, 1,  nDi_PIT_DR_HI_AL_1,			nIMG_WT_Lv_NOMAL_AL, 1); // 고수위 경보
	CtAniLamp( s_hTitle2, 276, 287, 1, 1,  nDi_PIT_DR_HI_AL_2,			nIMG_WT_Lv_NOMAL_AL, 1); // 고수위 경보
	CtAniLamp( s_hTitle2, 497, 287, 1, 1,  nDi_PIT_DR_HI_AL_3,			nIMG_WT_Lv_NOMAL_AL, 1); // 고수위 경보
	CtAniLamp( s_hTitle2, 276, 454, 1, 1,  nDi_PIT_DR_HI_AL_4,			nIMG_WT_Lv_NOMAL_AL, 1); // 고수위 경보
	CtAniLamp( s_hTitle2, 497, 454, 1, 1,  nDi_PIT_DR_HI_AL_5,			nIMG_WT_Lv_NOMAL_AL, 1); // 고수위 경보

	
//////////////////////////////////////////////////////////////////////////// page-3  ////////////////////////////////////////// 급배기휀 

	s_hTitle3 = SetPageLink();
	SetImage(s_hTitle3, 3);

	CtColorLamp( s_hTitle3,	593, 9, 44, 25,		nAI_OUTSIDE_TEMP,		rgbLAMP_BACK, rgbLAMP_TEXT); // 외기온도
	CtColorLamp( s_hTitle3,	725, 9, 44, 25,		nAI_OUTSIDE_HUM,		rgbLAMP_BACK, rgbLAMP_TEXT); // 외기습도

	CtAniLamp( s_hTitle3,		397, 209, 1, 1,		nDi_MC_IN_FAN_STA,					nIMG_FAN_STA,   4); // 기계실 급기		상태
	CtAniLamp( s_hTitle3,		502, 209, 1, 1,		nDi_MC_OUT_FAN_STA,					nIMG_FAN_STA,   4); // 기계실 배기		상태
	CtImgButton( s_hTitle3,		436, 209, 61, 35,		nDO_MC_IN_FAN_SST,				nIMG_STOP); // 기계실	급기 기동/정지
	CtImgButton( s_hTitle3,		541, 209, 61, 35,		nDO_MC_OUT_FAN_SST,				nIMG_STOP); // 기계실	배기 기동/정지
	CtImgButton( s_hTitle3,		607, 209, 61, 35,		nBD_MC_FAN_SC_AUTO,				nIMG_AUTO); // 기계실 스케줄
	
	CtAniLamp( s_hTitle3,		397, 321, 1, 1,		nDi_PW_IN_FAN_STA,					nIMG_FAN_STA,   4); // 전기실 급기		상태
	CtAniLamp( s_hTitle3,		502, 321, 1, 1,		nDi_PW_OUT_FAN_STA,					nIMG_FAN_STA,   4); // 전기실 배기		상태
	CtImgButton( s_hTitle3,		436, 321, 61, 35,		nDO_PW_IN_FAN_SST,				nIMG_STOP); // 전기실	급기 기동/정지
	CtImgButton( s_hTitle3,		541, 321, 61, 35,		nDO_PW_OUT_FAN_SST,				nIMG_STOP); // 전기실	배기 기동/정지
	CtImgButton( s_hTitle3,		607, 321, 61, 35,		nBD_PW_FAN_SC_AUTO,				nIMG_AUTO); // 전기실 스케줄

	CtAniLamp( s_hTitle3,		343, 435, 1, 1,		nDi_PIT_OUT_FAN_STA,					nIMG_FAN_STA,   4); // PIT 배기		상태
	CtImgButton( s_hTitle3,		381, 435, 61, 35,		nDO_PIT_OUT_FAN_SST,				nIMG_STOP); // PIT	배기 기동/정지
	CtImgButton( s_hTitle3,		447, 435, 61, 35,		nBD_PIT_FAN_SC_AUTO,				nIMG_AUTO); // PIT 스케줄


//////////////////////////////////////////////////////////////////////////// page-4  ////////////////////////////////////////// FCU 시스템 

	s_hTitle4 = SetPageLink();
	SetImage(s_hTitle4, 4);

	CtColorLamp( s_hTitle4,	593, 9, 44, 25,		nAI_OUTSIDE_TEMP,		rgbLAMP_BACK, rgbLAMP_TEXT); // 외기온도
	CtColorLamp( s_hTitle4,	725, 9, 44, 25,		nAI_OUTSIDE_HUM,		rgbLAMP_BACK, rgbLAMP_TEXT); // 외기습도

	CtAniLamp( s_hTitle4,		250, 139, 1, 1,		nDi_1F_FCU_STA_1,		 nIMG_On_Off_STA, 0); // 1층 A동 FCU 상태
	CtImgButton( s_hTitle4,		290, 139, 61, 35,    nDO_1F_FCU_SST_1,         nIMG_STOP); //  1층 A동 FCU 기동/정지
	CtImgButton( s_hTitle4,		356, 139, 61, 35,	nBD_1F_FCU_SC_AUTO_1,	  nIMG_AUTO); //  1층 A동 FCU 스케줄  자동/수동

	CtAniLamp( s_hTitle4,		587, 139, 1, 1,		nDi_1F_FCU_STA_2,		 nIMG_On_Off_STA, 0); // 1층 B동 FCU 상태
	CtImgButton( s_hTitle4,		627, 139, 61, 35,    nDO_1F_FCU_SST_2,         nIMG_STOP); //  1층 B동 FCU 기동/정지
	CtImgButton( s_hTitle4,		693, 139, 61, 35,	nBD_1F_FCU_SC_AUTO_2,	  nIMG_AUTO); //  1층 B동 FCU 스케줄  자동/수동

	CtAniLamp( s_hTitle4,		250, 253, 1, 1,		nDi_2F_FCU_STA_1,		 nIMG_On_Off_STA, 0); // 2층 A동 FCU 상태
	CtImgButton( s_hTitle4,		290, 253, 61, 35,    nDO_2F_FCU_SST_1,         nIMG_STOP); //  2층 A동 FCU 기동/정지
	CtImgButton( s_hTitle4,		356, 253, 61, 35,	nBD_2F_FCU_SC_AUTO_1,	  nIMG_AUTO); //  2층 A동 FCU 스케줄  자동/수동

	CtAniLamp( s_hTitle4,		587, 253, 1, 1,		nDi_2F_FCU_STA_2,		 nIMG_On_Off_STA, 0); // 2층 B동 FCU 상태
	CtImgButton( s_hTitle4,		627, 253, 61, 35,    nDO_2F_FCU_SST_2,         nIMG_STOP); //  2층 B동 FCU 기동/정지
	CtImgButton( s_hTitle4,		693, 253, 61, 35,	nBD_2F_FCU_SC_AUTO_2,	  nIMG_AUTO); //  2층 B동 FCU 스케줄  자동/수동

	CtAniLamp( s_hTitle4,		250, 368, 1, 1,		nDi_3F_FCU_STA_1,		 nIMG_On_Off_STA, 0); // 3층 A동 FCU 상태
	CtImgButton( s_hTitle4,		290, 368, 61, 35,    nDO_3F_FCU_SST_1,         nIMG_STOP); //  3층 A동 FCU 기동/정지
	CtImgButton( s_hTitle4,		356, 368, 61, 35,	nBD_3F_FCU_SC_AUTO_1,	  nIMG_AUTO); //  3층 A동 FCU 스케줄  자동/수동

	CtAniLamp( s_hTitle4,		587, 368, 1, 1,		nDi_3F_FCU_STA_2,		 nIMG_On_Off_STA, 0); // 3층 B동 FCU 상태
	CtImgButton( s_hTitle4,		627, 368, 61, 35,    nDO_3F_FCU_SST_2,         nIMG_STOP); //  3층 B동 FCU 기동/정지
	CtImgButton( s_hTitle4,		693, 368, 61, 35,	nBD_3F_FCU_SC_AUTO_2,	  nIMG_AUTO); //  3층 B동 FCU 스케줄  자동/수동


	CtAniLamp( s_hTitle4,		250, 489, 1, 1,		nDi_4F_FCU_STA_1,		 nIMG_On_Off_STA, 0); // 4층 A동 FCU 상태
	CtImgButton( s_hTitle4,		290, 489, 61, 35,    nDO_4F_FCU_SST_1,         nIMG_STOP); //  4층 A동 FCU 기동/정지
	CtImgButton( s_hTitle4,		356, 489, 61, 35,	nBD_4F_FCU_SC_AUTO_1,	  nIMG_AUTO); //  4층 A동 FCU 스케줄  자동/수동

	CtAniLamp( s_hTitle4,		587, 489, 1, 1,		nDi_4F_FCU_STA_2,		 nIMG_On_Off_STA, 0); // 4층 B동 FCU 상태
	CtImgButton( s_hTitle4,		627, 489, 61, 35,    nDO_4F_FCU_SST_2,         nIMG_STOP); //  4층 B동 FCU 기동/정지
	CtImgButton( s_hTitle4,		693, 489, 61, 35,	nBD_4F_FCU_SC_AUTO_2,	  nIMG_AUTO); //  4층 B동 FCU 스케줄  자동/수동



//////////////////////////////////////////////////////////////////////////// page-5  ////////////////////////////////////////// 난방밸브 시스템 

	s_hTitle5 = SetPageLink();
	SetImage(s_hTitle5, 5);

	CtColorLamp( s_hTitle5,	593, 9, 44, 25,		nAI_OUTSIDE_TEMP,		rgbLAMP_BACK, rgbLAMP_TEXT); // 외기온도
	CtColorLamp( s_hTitle5,	725, 9, 44, 25,		nAI_OUTSIDE_HUM,		rgbLAMP_BACK, rgbLAMP_TEXT); // 외기습도	
	

	CtColorLamp( s_hTitle5,		185, 142, 43, 28,	nAI_1F_IN_TEMP_1,			rgbLAMP_BACK, rgbLAMP_TEXT); //  1층 A동 FCU 난방 온도
	CtColorButton( s_hTitle5,	248, 139, 54, 29,	nAO_1F_FCU_VALVE_1,			rgbBTN_BACK, rgbBTN_TEXT); //  1층 A동 FCU 밸브 출력값
	CtColorButton( s_hTitle5,	314, 139, 54, 29,	nAD_1F_FCU_VALVE_VAL_1,			rgbBTN_BACK, rgbBTN_TEXT); //  1층 A동 FCU 온도설정값
	CtImgButton( s_hTitle5,		380, 139, 61, 35,	nBD_1F_FCU_VALVE_AUTO_1,	  nIMG_AUTO); //  1층 A동 FCU 온도값  자동/수동

	CtColorLamp( s_hTitle5,		532, 142, 43, 28,	nAI_1F_IN_TEMP_2,			rgbLAMP_BACK, rgbLAMP_TEXT); //  1층 B동 FCU 난방 온도
	CtColorButton( s_hTitle5,	595, 139, 54, 29,	nAO_1F_FCU_VALVE_2,			rgbBTN_BACK, rgbBTN_TEXT); //  1층 B동 FCU 밸브 출력값
	CtColorButton( s_hTitle5,	661, 139, 54, 29,	nAD_1F_FCU_VALVE_VAL_2,			rgbBTN_BACK, rgbBTN_TEXT); //  1층 B동 FCU 온도설정값
	CtImgButton( s_hTitle5,		727, 139, 61, 35,	nBD_1F_FCU_VALVE_AUTO_2,	  nIMG_AUTO); //  1층 B동 FCU 온도값  자동/수동

	CtColorLamp( s_hTitle5,		185, 256, 43, 28,	nAI_2F_IN_TEMP_1,			rgbLAMP_BACK, rgbLAMP_TEXT); //  2층 A동 FCU 난방 온도
	CtColorButton( s_hTitle5,	248, 253, 54, 29,	nAO_2F_FCU_VALVE_1,			rgbBTN_BACK, rgbBTN_TEXT); //  2층 A동 FCU 밸브 출력값
	CtColorButton( s_hTitle5,	314, 253, 54, 29,	nAD_2F_FCU_VALVE_VAL_1,			rgbBTN_BACK, rgbBTN_TEXT); //  2층 A동 FCU 온도설정값
	CtImgButton( s_hTitle5,		380, 253, 61, 35,	nBD_2F_FCU_VALVE_AUTO_1,	  nIMG_AUTO); //  2층 A동 FCU 온도값  자동/수동

	CtColorLamp( s_hTitle5,		532, 256, 43, 28,	nAI_2F_IN_TEMP_2,			rgbLAMP_BACK, rgbLAMP_TEXT); //  2층 B동 FCU 난방 온도
	CtColorButton( s_hTitle5,	595, 253, 54, 29,	nAO_2F_FCU_VALVE_2,			rgbBTN_BACK, rgbBTN_TEXT); //  2층 B동 FCU 밸브 출력값
	CtColorButton( s_hTitle5,	661, 253, 54, 29,	nAD_2F_FCU_VALVE_VAL_2,			rgbBTN_BACK, rgbBTN_TEXT); //  2층 B동 FCU 온도설정값
	CtImgButton( s_hTitle5,		727, 253, 61, 35,	nBD_2F_FCU_VALVE_AUTO_2,	  nIMG_AUTO); //  2층 B동 FCU 온도값  자동/수동

	CtColorLamp( s_hTitle5,		185, 371, 43, 28,	nAI_3F_IN_TEMP_1,			rgbLAMP_BACK, rgbLAMP_TEXT); //  3층 A동 FCU 난방 온도
	CtColorButton( s_hTitle5,	248, 368, 54, 29,	nAO_3F_FCU_VALVE_1,			rgbBTN_BACK, rgbBTN_TEXT); //  3층 A동 FCU 밸브 출력값
	CtColorButton( s_hTitle5,	314, 368, 54, 29,	nAD_3F_FCU_VALVE_VAL_1,			rgbBTN_BACK, rgbBTN_TEXT); //  3층 A동 FCU 온도설정값
	CtImgButton( s_hTitle5,		380, 368, 61, 35,	nBD_3F_FCU_VALVE_AUTO_1,	  nIMG_AUTO); //  3층 A동 FCU 온도값  자동/수동

	CtColorLamp( s_hTitle5,		532, 371, 43, 28,	nAI_3F_IN_TEMP_2,			rgbLAMP_BACK, rgbLAMP_TEXT); //  3층 B동 FCU 난방 온도
	CtColorButton( s_hTitle5,	595, 368, 54, 29,	nAO_3F_FCU_VALVE_2,			rgbBTN_BACK, rgbBTN_TEXT); //  3층 B동 FCU 밸브 출력값
	CtColorButton( s_hTitle5,	661, 368, 54, 29,	nAD_3F_FCU_VALVE_VAL_2,			rgbBTN_BACK, rgbBTN_TEXT); //  3층 B동 FCU 온도설정값
	CtImgButton( s_hTitle5,		727, 368, 61, 35,	nBD_3F_FCU_VALVE_AUTO_2,	  nIMG_AUTO); //  3층 B동 FCU 온도값  자동/수동

	CtColorLamp( s_hTitle5,		185, 492, 43, 28,	nAI_4F_IN_TEMP_1,			rgbLAMP_BACK, rgbLAMP_TEXT); //  4층 A동 FCU 난방 온도
	CtColorButton( s_hTitle5,	248, 489, 54, 29,	nAO_4F_FCU_VALVE_1,			rgbBTN_BACK, rgbBTN_TEXT); //  4층 A동 FCU 밸브 출력값
	CtColorButton( s_hTitle5,	314, 489, 54, 29,	nAD_4F_FCU_VALVE_VAL_1,			rgbBTN_BACK, rgbBTN_TEXT); //  4층 A동 FCU 온도설정값
	CtImgButton( s_hTitle5,		380, 489, 61, 35,	nBD_4F_FCU_VALVE_AUTO_1,	  nIMG_AUTO); //  4층 A동 FCU 온도값  자동/수동

	CtColorLamp( s_hTitle5,		532, 492, 43, 28,	nAI_4F_IN_TEMP_2,			rgbLAMP_BACK, rgbLAMP_TEXT); //  4층 B동 FCU 난방 온도
	CtColorButton( s_hTitle5,	595, 489, 54, 29,	nAO_4F_FCU_VALVE_2,			rgbBTN_BACK, rgbBTN_TEXT); //  4층 B동 FCU 밸브 출력값
	CtColorButton( s_hTitle5,	661, 489, 54, 29,	nAD_4F_FCU_VALVE_VAL_2,			rgbBTN_BACK, rgbBTN_TEXT); //  4층 B동 FCU 온도설정값
	CtImgButton( s_hTitle5,		727, 489, 61, 35,	nBD_4F_FCU_VALVE_AUTO_2,	  nIMG_AUTO); //  4층 B동 FCU 온도값  자동/수동

	

////////////////////////////////////////////////////////////page-6///////////////////////////////////////////// 급탕보일러

	s_hTitle6 = SetPageLink();
	SetImage( s_hTitle6, 6);

	CtColorLamp( s_hTitle6,	593, 9, 44, 25,		nAI_OUTSIDE_TEMP,		rgbLAMP_BACK, rgbLAMP_TEXT); // 외기온도
	CtColorLamp( s_hTitle6,	725, 9, 44, 25,		nAI_OUTSIDE_HUM,		rgbLAMP_BACK, rgbLAMP_TEXT); // 외기습도
	
	CtAniLamp( s_hTitle6,	171, 251, 1, 1,  nDi_HOT_BO_STA,		 nIMG_BO_STA, 4); // 보일러 상태 
	CtAniLamp( s_hTitle6,	159, 298, 1, 1,  nDi_HOT_BO_AL,		 nIMG_NOMAL_ALARM, 0); // 보일러 경보
	CtImgButton( s_hTitle6, 154, 411, 61, 35,    nDO_HOT_BO_SST,       nIMG_STOP); // 보일러 기동/정지	
	CtImgButton( s_hTitle6,	153, 149, 61, 35,	    nBD_HOT_BO_SC_AUTO,	  nIMG_AUTO); // 보일러 스케줄 자동/수동

	CtAniLamp( s_hTitle6,	300, 298, 1, 1,  nDi_HOT_CV_PUMP_STA_1,		 nIMG_CV_PUMP_STA_2, 3); //대류 순환펌프 -1 상태
	CtAniLamp( s_hTitle6,	300, 361, 1, 1,  nDi_HOT_CV_PUMP_STA_2,		 nIMG_CV_PUMP_STA_2, 3); //대류 순환펌프 -2 상태
	CtImgButton( s_hTitle6,  357, 291, 61, 35,    nDO_HOT_CV_PUMP_SST_1,       nIMG_STOP); // 대류순환 펌프 -1 기동/정지
	CtImgButton( s_hTitle6,  357, 334, 61, 35,    nDO_HOT_CV_PUMP_SST_2,       nIMG_STOP); // 대류순환 펌프 -2 기동/정지

	CtColorButton( s_hTitle6,	239, 521, 54, 29,		nAD_HOT_CV_PUMP_On_VAL,			rgbBTN_BACK, rgbBTN_TEXT); // 대류 순환 펌프 기동값
	CtColorButton( s_hTitle6,	304, 521, 54, 29,		nAD_HOT_CV_PUMP_Off_VAL,			rgbBTN_BACK, rgbBTN_TEXT); // 대류 순환 펌프  정지값
	CtImgButton( s_hTitle6,	369, 521, 61, 35,	    nBD_HOT_CV_PUMP_TEMP_AUTO,	  nIMG_AUTO); // 대류펌프 온도값  자동/수동

	CtColorLamp( s_hTitle6,	525, 157, 48, 27,	nAI_HOT_IN_TEMP,			rgbLAMP_BACK, rgbLAMP_TEXT); // 급탕 공급 온도
	CtColorLamp( s_hTitle6,	696, 328, 48, 27,	nAI_HOT_OUT_TEMP,			rgbLAMP_BACK, rgbLAMP_TEXT); // 급탕 환수 온도

	CtColorLamp( s_hTitle6,	673, 97, 48, 27,	nAI_OIL_Lv,			rgbLAMP_BACK, rgbLAMP_TEXT); // 경유탱크 유위

	CtAniLamp( s_hTitle6,	567, 341, 1, 1,  nDi_HOT_CY_PUMP_STA_1,		 nIMG_CV_PUMP_STA_2, 3); //급탕 순환펌프 -1 상태
	CtAniLamp( s_hTitle6,	567, 403, 1, 1,  nDi_HOT_CY_PUMP_STA_2,		 nIMG_CV_PUMP_STA_2, 3); //급탕 순환펌프 -2 상태
	CtImgButton( s_hTitle6,  616, 341, 61, 35,    nDO_HOT_CY_PUMP_SST_1,       nIMG_STOP); // 급탕순환 펌프 -1 기동/정지
	CtImgButton( s_hTitle6,  616, 384, 61, 35,    nDO_HOT_CY_PUMP_SST_2,       nIMG_STOP); // 급탕순환 펌프 -2 기동/정지

	CtColorButton( s_hTitle6,	568, 521, 54, 29,		nAD_HOT_CY_PUMP_On_VAL,			rgbBTN_BACK, rgbBTN_TEXT); // 급탕 순환 펌프 기동값
	CtColorButton( s_hTitle6,	633, 521, 54, 29,		nAD_HOT_CY_PUMP_Off_VAL,			rgbBTN_BACK, rgbBTN_TEXT); // 급탕 순환 펌프  정지값
	CtImgButton( s_hTitle6,	698, 521, 61, 35,	    nBD_HOT_CY_PUMP_TEMP_AUTO,	  nIMG_AUTO); // 급탕 펌프 온도값  자동/수동


////////////////////////////////////////////////////////////page-7///////////////////////////////////////////// 난방보일러

	s_hTitle7 = SetPageLink();
	SetImage( s_hTitle7, 7);

	CtColorLamp( s_hTitle7,	593, 9, 44, 25,		nAI_OUTSIDE_TEMP,		rgbLAMP_BACK, rgbLAMP_TEXT); // 외기온도
	CtColorLamp( s_hTitle7,	725, 9, 44, 25,		nAI_OUTSIDE_HUM,		rgbLAMP_BACK, rgbLAMP_TEXT); // 외기습도

	CtAniLamp( s_hTitle7,	216, 97, 1, 1,  nDi_HEATING_BO_STA_1,		 nIMG_BO_STA, 4); // 보일러 상태 
	CtAniLamp( s_hTitle7,	201, 127, 1, 1,  nDi_HEATING_BO_AL_1,		 nIMG_NOMAL_ALARM, 0); // 보일러 경보	
	CtImgButton( s_hTitle7,	 652, 103, 61, 35,		nDO_HEATING_BO_SST_1,				nIMG_STOP); // 보일러 기동/정지
	CtImgButton( s_hTitle7,	 718, 103, 61, 35,		nBD_HEATING_BO_SC_AUTO_1,				nIMG_AUTO); // 보일러 스케줄	
	
	CtAniLamp( s_hTitle7,	399, 97, 1, 1,  nDi_HEATING_BO_STA_2,		 nIMG_BO_STA, 4); // 보일러 상태 
	CtAniLamp( s_hTitle7,	385, 127, 1, 1,  nDi_HEATING_BO_AL_2,		 nIMG_NOMAL_ALARM, 0); // 보일러 경보							
	CtImgButton( s_hTitle7,	 652, 193, 61, 35,		nDO_HEATING_BO_SST_2,				nIMG_STOP); // 보일러 기동/정지
	CtImgButton( s_hTitle7,	 718, 193, 61, 35,		nBD_HEATING_BO_SC_AUTO_2,				nIMG_AUTO); // 보일러 스케줄

	CtColorLamp( s_hTitle7,	109, 370, 44, 25,		nAI_HEATING_IN_TEMP_1,		rgbLAMP_BACK, rgbLAMP_TEXT); // 난방 공급온도 -1
	CtColorLamp( s_hTitle7,	275, 311, 44, 25,		nAI_HEATING_OUT_TEMP_1,		rgbLAMP_BACK, rgbLAMP_TEXT); // 난방 환수온도 -1 
	CtColorLamp( s_hTitle7,	458, 370, 44, 25,		nAI_HEATING_IN_TEMP_2,		rgbLAMP_BACK, rgbLAMP_TEXT); // 난방 공급온도 -2 
	CtColorLamp( s_hTitle7,	411, 311, 44, 25,		nAI_HEATING_OUT_TEMP_2,		rgbLAMP_BACK, rgbLAMP_TEXT); // 난방 환수온도 -2

	CtAniLamp( s_hTitle7,	239, 430, 1, 1,  nDi_HEATING_CY_PUMP_STA_1,		 nIMG_CV_PUMP_STA_3, 3); //난방 순환펌프 -1 상태
	CtAniLamp( s_hTitle7,	306, 430, 1, 1,  nDi_HEATING_CY_PUMP_STA_2,		 nIMG_CV_PUMP_STA_3, 3); //난방 순환펌프 -1 상태
	CtAniLamp( s_hTitle7,	374, 430, 1, 1,  nDi_HEATING_CY_PUMP_STA_3,		 nIMG_CV_PUMP_STA_3, 3); //난방 순환펌프 -1 상태

	CtImgButton( s_hTitle7,	 520, 473, 61, 35,		nDO_HEATING_CY_PUMP_SST_1,				nIMG_STOP); // 난방순환펌프 -1 기동/정지
	CtImgButton( s_hTitle7,	 586, 473, 61, 35,		nDO_HEATING_CY_PUMP_SST_2,				nIMG_STOP); // 난방순환펌프 -2 기동/정지
	CtImgButton( s_hTitle7,	 652, 473, 61, 35,		nDO_HEATING_CY_PUMP_SST_3,				nIMG_STOP); // 난방순환펌프 -3 기동/정지
	CtImgButton( s_hTitle7,	 718, 473, 61, 35,		nBD_HEATING_CY_PUMP_SC_AUTO,			nIMG_AUTO); // 난방순환펌프 스케줄

//////////////////////////////////////////////// setBottom  ///////////////////////////////////////////
	SetBottom(g_hTitle);
	SetBottom(s_hTitle2);
	SetBottom(s_hTitle3);
	SetBottom(s_hTitle4);
	SetBottom(s_hTitle5);
	SetBottom(s_hTitle6);
	SetBottom(s_hTitle7);



	
}

// 실 동작 프로세스 과정
void UserProMain( void)
{

	///////////////////
	SetF( nAD_WT_Lv_IMG, GetF( nAI_WT_Lv) / 10.); //
	///////////////////////

////////////////////////////////////////////// 동작 로직 //////////////////////////////////////////////////////////

	if(GetB(nBD_MC_FAN_SC_AUTO)) // 기계실 FAN 스케줄
	{
		if(GetB(nSC_MC_FAN))
		{
			SetB(nDO_MC_IN_FAN_SST, TRUE);
			SetB(nDO_MC_OUT_FAN_SST, TRUE);
		}
		else
		{
			SetB(nDO_MC_IN_FAN_SST, FALSE);
			SetB(nDO_MC_OUT_FAN_SST, FALSE);
		}
	}
	//
	if(GetB(nBD_PW_FAN_SC_AUTO)) // 전기실 FAN 스케줄
	{
		if(GetB(nSC_PW_FAN))
		{
			SetB(nDO_PW_IN_FAN_SST, TRUE);
			SetB(nDO_PW_OUT_FAN_SST, TRUE);
		}
		else
		{
			SetB(nDO_PW_IN_FAN_SST, FALSE);
			SetB(nDO_PW_OUT_FAN_SST, FALSE);
		}
	}
	//
	if(GetB(nBD_PIT_FAN_SC_AUTO)) // PIT FAN 스케줄
	{
		if(GetB(nSC_PIT_FAN))
		{
			SetB(nDO_PIT_OUT_FAN_SST, TRUE);
		}
		else
		{
			SetB(nDO_PIT_OUT_FAN_SST, FALSE);
		}
	}

	/////////////////////// FCU 시스템

	if(GetB(nBD_1F_FCU_SC_AUTO_1)) // 1층 A동 FCU 스케줄 자동/수동
	{
		if(GetB(nSC_1F_FCU_1))
		{
			SetB(nDO_1F_FCU_SST_1, TRUE);
		}
		else
		{
			SetB(nDO_1F_FCU_SST_1, FALSE);
		}
	}
	//
	if(GetB(nBD_1F_FCU_SC_AUTO_2)) // 1층 B동 FCU 스케줄 자동/수동
	{
		if(GetB(nSC_1F_FCU_2))
		{
			SetB(nDO_1F_FCU_SST_2, TRUE);
		}
		else
		{
			SetB(nDO_1F_FCU_SST_2, FALSE);
		}
	}

	/////////////////
	if(GetB(nBD_2F_FCU_SC_AUTO_1)) // 2층 A동 FCU 스케줄 자동/수동
	{
		if(GetB(nSC_2F_FCU_1))
		{
			SetB(nDO_2F_FCU_SST_1, TRUE);
		}
		else
		{
			SetB(nDO_2F_FCU_SST_1, FALSE);
		}
	}
	//
	if(GetB(nBD_2F_FCU_SC_AUTO_2)) // 2층 B동 FCU 스케줄 자동/수동
	{
		if(GetB(nSC_2F_FCU_2))
		{
			SetB(nDO_2F_FCU_SST_2, TRUE);
		}
		else
		{
			SetB(nDO_2F_FCU_SST_2, FALSE);
		}
	}

	/////////////////
	if(GetB(nBD_3F_FCU_SC_AUTO_1)) // 3층 A동 FCU 스케줄 자동/수동
	{
		if(GetB(nSC_3F_FCU_1))
		{
			SetB(nDO_3F_FCU_SST_1, TRUE);
		}
		else
		{
			SetB(nDO_3F_FCU_SST_1, FALSE);
		}
	}
	//
	if(GetB(nBD_3F_FCU_SC_AUTO_2)) // 3층 B동 FCU 스케줄 자동/수동
	{
		if(GetB(nSC_3F_FCU_2))
		{
			SetB(nDO_3F_FCU_SST_2, TRUE);
		}
		else
		{
			SetB(nDO_3F_FCU_SST_2, FALSE);
		}
	}

	/////////////////
	if(GetB(nBD_4F_FCU_SC_AUTO_1)) // 4층 A동 FCU 스케줄 자동/수동
	{
		if(GetB(nSC_4F_FCU_1))
		{
			SetB(nDO_4F_FCU_SST_1, TRUE);
		}
		else
		{
			SetB(nDO_4F_FCU_SST_1, FALSE);
		}
	}
	//
	if(GetB(nBD_4F_FCU_SC_AUTO_2)) // 4층 B동 FCU 스케줄 자동/수동
	{
		if(GetB(nSC_4F_FCU_2))
		{
			SetB(nDO_4F_FCU_SST_2, TRUE);
		}
		else
		{
			SetB(nDO_4F_FCU_SST_2, FALSE);
		}
	}
////////////////////////////////////// 난방 밸브

	if(GetB(nBD_1F_FCU_VALVE_AUTO_1)) // 1층 A동 난방밸브
	{
		if(GetF(nAI_1F_IN_TEMP_1) < GetF(nAD_1F_FCU_VALVE_VAL_1))
		{
			SetF(nAO_1F_FCU_VALVE_1, (GetF(nAD_1F_FCU_VALVE_VAL_1) - GetF(nAI_1F_IN_TEMP_1)) * 20 );

			if(GetF(nAO_1F_FCU_VALVE_1) >= 100)
			{
				SetF(nAO_1F_FCU_VALVE_1, 100);
			}
		}
		else if(GetF(nAI_1F_IN_TEMP_1) > GetF(nAD_1F_FCU_VALVE_VAL_1))
		{
			SetF(nAO_1F_FCU_VALVE_1, 0);
		}
	}
	//
	if(GetB(nBD_1F_FCU_VALVE_AUTO_2)) // 1층 B동 난방밸브
	{
		if(GetF(nAI_1F_IN_TEMP_2) < GetF(nAD_1F_FCU_VALVE_VAL_2))
		{
			SetF(nAO_1F_FCU_VALVE_2, (GetF(nAD_1F_FCU_VALVE_VAL_2) - GetF(nAI_1F_IN_TEMP_2)) * 20 );

			if(GetF(nAO_1F_FCU_VALVE_2) >= 100)
			{
				SetF(nAO_1F_FCU_VALVE_2, 100);
			}
		}
		else if(GetF(nAI_1F_IN_TEMP_2) > GetF(nAD_1F_FCU_VALVE_VAL_2))
		{
			SetF(nAO_1F_FCU_VALVE_2, 0);
		}
	}

	///////////////
	if(GetB(nBD_2F_FCU_VALVE_AUTO_1)) // 2층 A동 난방밸브
	{
		if(GetF(nAI_2F_IN_TEMP_1) < GetF(nAD_2F_FCU_VALVE_VAL_1))
		{
			SetF(nAO_2F_FCU_VALVE_1, (GetF(nAD_2F_FCU_VALVE_VAL_1) - GetF(nAI_2F_IN_TEMP_1)) * 20 );

			if(GetF(nAO_2F_FCU_VALVE_1) >= 100)
			{
				SetF(nAO_2F_FCU_VALVE_1, 100);
			}
		}
		else if(GetF(nAI_2F_IN_TEMP_1) > GetF(nAD_2F_FCU_VALVE_VAL_1))
		{
			SetF(nAO_2F_FCU_VALVE_1, 0);
		}
	}
	//
	if(GetB(nBD_2F_FCU_VALVE_AUTO_2)) // 1층 B동 난방밸브
	{
		if(GetF(nAI_2F_IN_TEMP_2) < GetF(nAD_2F_FCU_VALVE_VAL_2))
		{
			SetF(nAO_2F_FCU_VALVE_2, (GetF(nAD_2F_FCU_VALVE_VAL_2) - GetF(nAI_2F_IN_TEMP_2)) * 20 );

			if(GetF(nAO_2F_FCU_VALVE_2) >= 100)
			{
				SetF(nAO_2F_FCU_VALVE_2, 100);
			}
		}
		else if(GetF(nAI_2F_IN_TEMP_2) > GetF(nAD_2F_FCU_VALVE_VAL_2))
		{
			SetF(nAO_2F_FCU_VALVE_2, 0);
		}
	}

	///////////////
	if(GetB(nBD_3F_FCU_VALVE_AUTO_1)) // 3층 A동 난방밸브
	{
		if(GetF(nAI_3F_IN_TEMP_1) < GetF(nAD_3F_FCU_VALVE_VAL_1))
		{
			SetF(nAO_3F_FCU_VALVE_1, (GetF(nAD_3F_FCU_VALVE_VAL_1) - GetF(nAI_3F_IN_TEMP_1)) * 20 );

			if(GetF(nAO_3F_FCU_VALVE_1) >= 100)
			{
				SetF(nAO_3F_FCU_VALVE_1, 100);
			}
		}
		else if(GetF(nAI_3F_IN_TEMP_1) > GetF(nAD_3F_FCU_VALVE_VAL_1))
		{
			SetF(nAO_3F_FCU_VALVE_1, 0);
		}
	}
	//
	if(GetB(nBD_3F_FCU_VALVE_AUTO_2)) // 3층 B동 난방밸브
	{
		if(GetF(nAI_3F_IN_TEMP_2) < GetF(nAD_3F_FCU_VALVE_VAL_2))
		{
			SetF(nAO_3F_FCU_VALVE_2, (GetF(nAD_3F_FCU_VALVE_VAL_2) - GetF(nAI_3F_IN_TEMP_2)) * 20 );

			if(GetF(nAO_3F_FCU_VALVE_2) >= 100)
			{
				SetF(nAO_3F_FCU_VALVE_2, 100);
			}
		}
		else if(GetF(nAI_3F_IN_TEMP_2) > GetF(nAD_3F_FCU_VALVE_VAL_2))
		{
			SetF(nAO_3F_FCU_VALVE_2, 0);
		}
	}

	///////////////
	if(GetB(nBD_4F_FCU_VALVE_AUTO_1)) // 4층 A동 난방밸브
	{
		if(GetF(nAI_4F_IN_TEMP_1) < GetF(nAD_4F_FCU_VALVE_VAL_1))
		{
			SetF(nAO_4F_FCU_VALVE_1, (GetF(nAD_4F_FCU_VALVE_VAL_1) - GetF(nAI_4F_IN_TEMP_1)) * 20 );

			if(GetF(nAO_4F_FCU_VALVE_1) >= 100)
			{
				SetF(nAO_4F_FCU_VALVE_1, 100);
			}
		}
		else if(GetF(nAI_4F_IN_TEMP_1) > GetF(nAD_4F_FCU_VALVE_VAL_1))
		{
			SetF(nAO_4F_FCU_VALVE_1, 0);
		}
	}
	//
	if(GetB(nBD_4F_FCU_VALVE_AUTO_2)) // 4층 B동 난방밸브
	{
		if(GetF(nAI_4F_IN_TEMP_2) < GetF(nAD_4F_FCU_VALVE_VAL_2))
		{
			SetF(nAO_4F_FCU_VALVE_2, (GetF(nAD_4F_FCU_VALVE_VAL_2) - GetF(nAI_4F_IN_TEMP_2)) * 20 );

			if(GetF(nAO_4F_FCU_VALVE_2) >= 100)
			{
				SetF(nAO_4F_FCU_VALVE_2, 100);
			}
		}
		else if(GetF(nAI_4F_IN_TEMP_2) > GetF(nAD_4F_FCU_VALVE_VAL_2))
		{
			SetF(nAO_4F_FCU_VALVE_2, 0);
		}
	}

////////////////////////////////////// 보일러

	if(GetB(nBD_HOT_BO_SC_AUTO)) // 급탕 보일러 스케줄
	{
		if(GetB(nSC_HOT_BO))
		{
			SetB(nDO_HOT_BO_SST, TRUE);
		}
		else
		{
			SetB(nDO_HOT_BO_SST, FALSE);
		}
	}
	//
	if(GetB(nBD_HOT_CV_PUMP_TEMP_AUTO)) // 대류펌프 온도값 제어
	{
		if(GetF(nAI_HOT_IN_TEMP) < GetF(nAD_HOT_CV_PUMP_On_VAL))
		{
			SetB(nDO_HOT_CV_PUMP_SST_1, TRUE);
			SetB(nDO_HOT_CV_PUMP_SST_2, TRUE);
		}
		else if(GetF(nAI_HOT_IN_TEMP) >= GetF(nAD_HOT_CV_PUMP_Off_VAL))
		{
			SetB(nDO_HOT_CV_PUMP_SST_1, FALSE);
			SetB(nDO_HOT_CV_PUMP_SST_2, FALSE);
		}
	}
	//
	//
	if(GetB(nBD_HOT_CY_PUMP_TEMP_AUTO)) // 급탕 순환 펌프 온도값 제어
	{
		if(GetF(nAI_HOT_OUT_TEMP) < GetF(nAD_HOT_CY_PUMP_On_VAL))
		{
			SetB(nDO_HOT_CY_PUMP_SST_1, TRUE);
			SetB(nDO_HOT_CY_PUMP_SST_2, TRUE);
		}
		else if(GetF(nAI_HOT_OUT_TEMP) >= GetF(nAD_HOT_CY_PUMP_Off_VAL))
		{
			SetB(nDO_HOT_CY_PUMP_SST_1, FALSE);
			SetB(nDO_HOT_CY_PUMP_SST_2, FALSE);
		}
	}

	//////////////////////////////////////////////////////////////////////////

	if(GetB(nBD_HEATING_BO_SC_AUTO_1)) // 난방 보일러 -1 스케줄
	{
		if(GetB(nSC_HEATINEG_BO_1))
		{
			SetB(nDO_HEATING_BO_SST_1, TRUE);
		}
		else
		{
			SetB(nDO_HEATING_BO_SST_1, FALSE);
		}
	}

	if(GetB(nBD_HEATING_BO_SC_AUTO_2)) // 난방 보일러 -2 스케줄
	{
		if(GetB(nSC_HEATINEG_BO_2))
		{
			SetB(nDO_HEATING_BO_SST_2, TRUE);
		}
		else
		{
			SetB(nDO_HEATING_BO_SST_2, FALSE);
		}
	}

	if(GetB(nBD_HEATING_CY_PUMP_SC_AUTO)) // 난방 순환펌프 스케줄
	{
		if(GetB(nSC_HEATINEG_CY_PUMP))
		{
			SetB(nDO_HEATING_CY_PUMP_SST_1, TRUE);
			SetB(nDO_HEATING_CY_PUMP_SST_2, TRUE);
			SetB(nDO_HEATING_CY_PUMP_SST_3, TRUE);
		}
		else
		{
			SetB(nDO_HEATING_CY_PUMP_SST_1, FALSE);
			SetB(nDO_HEATING_CY_PUMP_SST_2, FALSE);
			SetB(nDO_HEATING_CY_PUMP_SST_3, FALSE);
		}
	}


//////////////////////////////////////////////////////////////////////////////////////////////////////////////////
	PASS_AD( nAD_1F_FCU_VALVE_VAL_1			 , nSW_1F_FCU_VALVE_VAL_1 );	// 1층 A동 냉/난방 밸브 온도 설정값 
	PASS_AD( nAD_2F_FCU_VALVE_VAL_1			 , nSW_2F_FCU_VALVE_VAL_1 );	// 2층 A동 냉/난방 밸브 온도 설정값 
	PASS_AD( nAD_3F_FCU_VALVE_VAL_1			 , nSW_3F_FCU_VALVE_VAL_1 );	// 3층 A동 냉/난방 밸브 온도 설정값 
	PASS_AD( nAD_4F_FCU_VALVE_VAL_1			 , nSW_4F_FCU_VALVE_VAL_1 );	// 4층 A동 냉/난방 밸브 온도 설정값 
	PASS_AD( nAD_1F_FCU_VALVE_VAL_2			 , nSW_1F_FCU_VALVE_VAL_2 );	// 1층 B동 냉/난방 밸브 온도 설정값 
	PASS_AD( nAD_2F_FCU_VALVE_VAL_2			 , nSW_2F_FCU_VALVE_VAL_2 );	// 2층 B동 냉/난방 밸브 온도 설정값 
	PASS_AD( nAD_3F_FCU_VALVE_VAL_2			 , nSW_3F_FCU_VALVE_VAL_2 );	// 3층 B동 냉/난방 밸브 온도 설정값 
	PASS_AD( nAD_4F_FCU_VALVE_VAL_2			 , nSW_4F_FCU_VALVE_VAL_2 );	// 4층 B동 냉/난방 밸브 온도 설정값 
	PASS_AD( nAD_HOT_CV_PUMP_On_VAL			 , nSW_HOT_CV_PUMP_On_VAL		 );	//  급탕 대류펌프 기동값	
	PASS_AD( nAD_HOT_CV_PUMP_Off_VAL		 , nSW_HOT_CV_PUMP_Off_VAL		 );	//  급탕 대류펌프 정지값
	PASS_AD( nAD_HOT_CY_PUMP_On_VAL			 , nSW_HOT_CY_PUMP_On_VAL		 );	//  급탕 순환펌프 기동값	
	PASS_AD( nAD_HOT_CY_PUMP_Off_VAL		 , nSW_HOT_CY_PUMP_Off_VAL		 );	//  급탕 순환펌프 정지값	
	
	PASS_AD( nAD_LOGIC_TITLE_1				 , nSW_LOGIC_TITLE_1			 );	// 로직 제목 값 넘겨주기

	PASS_BD( nBD_MC_FAN_SC_AUTO				 , nSB_MC_FAN_SC_AUTO				 );	 // 기계실 FAN 스케줄 자동/수동 
	PASS_BD( nBD_PW_FAN_SC_AUTO				 , nSB_PW_FAN_SC_AUTO				 );	 // 전기실 FAN 스케줄 자동/수동 
	PASS_BD( nBD_PIT_FAN_SC_AUTO			 , nSB_PIT_FAN_SC_AUTO				 );	 // PIT 배기 FAN 스케줄 자동/수동 

	PASS_BD( nBD_1F_FCU_SC_AUTO_1			 , nSB_1F_FCU_SC_AUTO_1		 );	 // 1층 A동 FCU 스케줄 자동/수동
	PASS_BD( nBD_1F_FCU_VALVE_AUTO_1		 , nSB_1F_FCU_VALVE_AUTO_1	 );	 // 1층 A동 FCU 밸브 온도값 제어 자동/수동
	PASS_BD( nBD_1F_FCU_SC_AUTO_2			 , nSB_1F_FCU_SC_AUTO_2		 );	 // 1층 B동 FCU 스케줄 자동/수동
	PASS_BD( nBD_1F_FCU_VALVE_AUTO_2		 , nSB_1F_FCU_VALVE_AUTO_2	 );	 // 1층 B동 FCU 밸브 온도값 제어 자동/수동
	PASS_BD( nBD_2F_FCU_SC_AUTO_1			 , nSB_2F_FCU_SC_AUTO_1		 );	 // 2층 A동 FCU 스케줄 자동/수동

	PASS_BD( nBD_2F_FCU_VALVE_AUTO_1		 , nSB_2F_FCU_VALVE_AUTO_1	 );	 // 2층 A동 FCU 밸브 온도값 제어 자동/수동
	PASS_BD( nBD_2F_FCU_SC_AUTO_2			 , nSB_2F_FCU_SC_AUTO_2		 );	 // 2층 B동 FCU 스케줄 자동/수동
	PASS_BD( nBD_2F_FCU_VALVE_AUTO_2		 , nSB_2F_FCU_VALVE_AUTO_2	 );	 // 2층 B동 FCU 밸브 온도값 제어 자동/수동
	PASS_BD( nBD_3F_FCU_SC_AUTO_1			 , nSB_3F_FCU_SC_AUTO_1		 );	 // 3층 A동 FCU 스케줄 자동/수동
	PASS_BD( nBD_3F_FCU_VALVE_AUTO_1		 , nSB_3F_FCU_VALVE_AUTO_1	 );	 // 3층 A동 FCU 밸브 온도값 제어 자동/수동
	PASS_BD( nBD_3F_FCU_SC_AUTO_2			 , nSB_3F_FCU_SC_AUTO_2		 );	 // 3층 B동 FCU 스케줄 자동/수동
	PASS_BD( nBD_3F_FCU_VALVE_AUTO_2		 , nSB_3F_FCU_VALVE_AUTO_2	 );	 // 3층 B동 FCU 밸브 온도값 제어 자동/수동
	PASS_BD( nBD_4F_FCU_SC_AUTO_1			 , nSB_4F_FCU_SC_AUTO_1		 );	 // 4층 A동 FCU 스케줄 자동/수동

	PASS_BD( nBD_4F_FCU_VALVE_AUTO_1		 , nSB_4F_FCU_VALVE_AUTO_1	 );	 // 4층 A동 FCU 밸브 온도값 제어 자동/수동
	PASS_BD( nBD_4F_FCU_SC_AUTO_2			 , nSB_4F_FCU_SC_AUTO_2		 );	 // 4층 B동 FCU 스케줄 자동/수동
	PASS_BD( nBD_4F_FCU_VALVE_AUTO_2		 , nSB_4F_FCU_VALVE_AUTO_2	 );	 // 4층 B동 FCU 밸브 온도값 제어 자동/수동
	PASS_BD( nBD_HOT_BO_SC_AUTO				 , nSB_HOT_BO_SC_AUTO		 );	 // 급탕 보일러 스케줄 자동/수동 
	PASS_BD( nBD_HOT_CV_PUMP_TEMP_AUTO		 , nSB_HOT_CV_PUMP_TEMP_AUTO	 );	 // 대류펌프 온도값 자동/수동 
	PASS_BD( nBD_HEATING_BO_SC_AUTO_1		 , nSB_HEATING_BO_SC_AUTO_1		 );	 // 난방보일러 -1 스케줄 자동/수동 
	PASS_BD( nBD_HEATING_BO_SC_AUTO_2		 , nSB_HEATING_BO_SC_AUTO_2		 );	 // 난방보일러 -2 스케줄 자동/수동 
	PASS_BD( nBD_HEATING_CY_PUMP_SC_AUTO	 , nSB_HEATING_CY_PUMP_SC_AUTO	 );	 // 난방 순환펌프  스케줄 자동/수동 

	PASS_BD( nBD_HOT_CY_PUMP_TEMP_AUTO		 , nSB_HOT_CY_PUMP_TEMP_AUTO	 );	 // 급탕 순환 펌프 온도값 자동/수동


///////////////////////////////////////////////////////////////////경보 알람 로직/////////////////////////////////////////////////////////////////////

	SetB( nALM_WT_HI               	,		GetB( nDi_WT_HI_AL              		));	// 저수조 고수위 경보 
	SetB( nALM_WT_LOW       		,		GetB( nDi_WT_LOW_AL       	 			));	// 저수조 저수위 경보
	SetB( nALM_BP		      		,		GetB( nDi_BP_AL					  		));	// 부스터 펌프 경보
	SetB( nALM_MC_DR_HI     	    ,		GetB( nDi_MC_DR_HI_AL       			));	// 기계실 배수 고수위 경보
	SetB( nALM_PIT_DR_HI_1         	,		GetB( nDi_PIT_DR_HI_AL_1        		));	// PIT -1 배수 고수위 경보
	SetB( nALM_PIT_DR_HI_2			,		GetB( nDi_PIT_DR_HI_AL_2		 		));	// PIT -2 배수 고수위 경보
	SetB( nALM_PIT_DR_HI_3  		,		GetB( nDi_PIT_DR_HI_AL_3    			));	// PIT -3 배수 고수위 경보
	SetB( nALM_PIT_DR_HI_4  		,		GetB( nDi_PIT_DR_HI_AL_4    			));	// PIT -4 배수 고수위 경보
	SetB( nALM_PIT_DR_HI_5  		,		GetB( nDi_PIT_DR_HI_AL_5    			));	// PIT -5 배수 고수위 경보
	SetB( nALM_HOT_BO       	    ,		GetB( nDi_HOT_BO_AL         			));	// 급탕 보일러 경보
	SetB( nALM_HEATING_BO_1        	,		GetB( nDi_HEATING_BO_AL_1       		));	// 난방 보일러 -1 경보
	SetB( nALM_HEATING_BO_2 		,		GetB( nDi_HEATING_BO_AL_2 	 			));	// 난방 보일러 -2 경보
									  

	if( GetB( nSP_ALARM_ON )) // 알람 상태 
	{
		if( GetB( nDi_Buzz_SST) ) // 부저스위치 상태 
			SetB( nSP_BUZZER_STOP, FALSE);
		SetB( nDO_AL_Buzz, GetB( nSP_BUZZER_STOP)); // 판넬 부저 입/출력
	}
	else
	{
		SetB( nDO_AL_Buzz, FALSE);
	}

	
}
