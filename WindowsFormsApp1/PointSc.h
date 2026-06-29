// 가평 양주 병영시설 E지역 - 현승 - 10.4Touch 

#ifndef _POINTSC_H_
#define _POINTSC_H_

#include "UbisMaster.h"

/////////////////////////////////////////////////////////////////////////////////////////// Di 정의 /////////////////////////

#define nDi_WT_HI_AL					nDI, 0, 0		// 저수조 고수위 경보
#define nDi_WT_LOW_AL					nDI, 0, 1		// 저수조 저수위 경보
#define nDi_MC_DR_HI_AL					nDI, 0, 2		// 기계실 배수 고수위 경보
#define nDi_PIT_DR_HI_AL_1				nDI, 0, 3		// PIT -1 배수 고수위 경보
#define nDi_PIT_DR_HI_AL_2				nDI, 0, 4		// PIT -2 배수 고수위 경보
#define nDi_PIT_DR_HI_AL_3				nDI, 0, 5		// PIT -3 배수 고수위 경보
#define nDi_PIT_DR_HI_AL_4				nDI, 0, 6		// PIT -4 배수 고수위 경보
#define nDi_PIT_DR_HI_AL_5				nDI, 0, 7		// PIT -5 배수 고수위 경보
#define nDi_BP_STA						nDI, 0, 8		// 부스터 펌프 상태
#define nDi_BP_AL						nDI, 0, 9		// 부스터 펌프 경보
#define nDi_HOT_BO_STA					nDI, 0, 10		// 급탕 보일러 상태
#define nDi_HOT_BO_AL					nDI, 0, 11		// 급탕 보일러 경보 
#define nDi_HOT_CY_PUMP_STA_1			nDI, 0, 12		// 급탕 순환펌프 -1 상태 
#define nDi_HOT_CY_PUMP_STA_2			nDI, 0, 13		// 급탕 순환펌프 -2 상태 
#define nDi_HOT_CV_PUMP_STA_1			nDI, 0, 14		// 급탕 대류 펌프 -1 상태 
#define nDi_HOT_CV_PUMP_STA_2			nDI, 0, 15		// 급탕 대류 펌프 -2 상태

#define nDi_HEATING_BO_STA_1			nDI, 1, 0		// 난방 보일러 -1 상태
#define nDi_HEATING_BO_AL_1				nDI, 1, 1		// 난방 보일러 -1 경보 
#define nDi_HEATING_BO_STA_2			nDI, 1, 2		// 난방 보일러 -2 상태
#define nDi_HEATING_BO_AL_2				nDI, 1, 3		// 난방 보일러 -2 경보
#define nDi_HEATING_CY_PUMP_STA_1		nDI, 1, 4		// 난방 순환펌프 -1 상태
#define nDi_HEATING_CY_PUMP_STA_2		nDI, 1, 5		// 난방 순환펌프 -2 상태
#define nDi_HEATING_CY_PUMP_STA_3		nDI, 1, 6		// 난방 순환펌프 -3 상태
#define nDi_MC_IN_FAN_STA				nDI, 1, 7		// 기계실 급기 상태
#define nDi_MC_OUT_FAN_STA				nDI, 1, 8		// 기계실 배기 상태
#define nDi_PW_IN_FAN_STA				nDI, 1, 9		// 전기실 급기 상태
#define nDi_PW_OUT_FAN_STA				nDI, 1, 10		// 전기실 배기 상태
#define nDi_PIT_OUT_FAN_STA				nDI, 1, 11		// PIT 배기 상태
#define nDi_1F_FCU_STA_1				nDI, 1, 12		// 1층 A동 FCU 상태
#define nDi_1F_FCU_STA_2				nDI, 1, 13		// 1층 B동 FCU 상태
#define nDi_2F_FCU_STA_1				nDI, 1, 14		// 2층 A동 FCU 상태
#define nDi_2F_FCU_STA_2				nDI, 1, 15		// 2층 B동 FCU 상태

#define nDi_3F_FCU_STA_1				nDI, 2, 0		// 3층 A동 FCU 상태
#define nDi_3F_FCU_STA_2				nDI, 2, 1		// 3층 B동 FCU 상태
#define nDi_4F_FCU_STA_1				nDI, 2, 2		// 4층 A동 FCU 상태
#define nDi_4F_FCU_STA_2				nDI, 2, 3		// 4층 B동 FCU 상태

#define nDi_Buzz_SST					nDI, 2, 15		// 부져 스위치 상태

//////////////////////////////////////////////////////////////////////////////////////////// Do 정의 /////////////////////////

#define nDO_HOT_BO_SST						nDO, 0, 0		// 급탕 보일러 기동/정지
#define nDO_HOT_CY_PUMP_SST_1				nDO, 0, 1		// 급탕 순환펌프 -1 기동/정지
#define nDO_HOT_CY_PUMP_SST_2				nDO, 0, 2		// 급탕 순환펌프 -2 기동/정지
#define nDO_HOT_CV_PUMP_SST_1				nDO, 0, 3		// 급탕 대류펌프 -1 기동/정지
#define nDO_HOT_CV_PUMP_SST_2				nDO, 0, 4		// 급탕 대류펌프 -2 기동/정지
#define nDO_HEATING_BO_SST_1				nDO, 0, 5		// 난방 보일러 -1 기동/정지
#define nDO_HEATING_BO_SST_2				nDO, 0, 6		// 난방 보일러 -2 기동/정지
#define nDO_HEATING_CY_PUMP_SST_1			nDO, 0, 7		// 난방 순환펌프 -1 기동/정지

#define nDO_HEATING_CY_PUMP_SST_2			nDO, 1, 0		// 난방 순환펌프 -2 기동/정지
#define nDO_HEATING_CY_PUMP_SST_3			nDO, 1, 1		// 난방 순환펌프 -3 기동/정지
#define nDO_MC_IN_FAN_SST					nDO, 1, 2		// 기계실 급기 기동/정지
#define nDO_MC_OUT_FAN_SST					nDO, 1, 3		// 기계실 배기 기동/정지
#define nDO_PW_IN_FAN_SST					nDO, 1, 4		// 전기실 급기 기동/정지
#define nDO_PW_OUT_FAN_SST					nDO, 1, 5		// 전기실 배기 기동/정지
#define nDO_PIT_OUT_FAN_SST					nDO, 1, 6		// PIT층 배기 기동/정지
#define nDO_1F_FCU_SST_1					nDO, 1, 7		// 1층 A동 FCU 기동/정지

#define nDO_1F_FCU_SST_2					nDO, 2, 0		// 1층 A동 FCU 기동/정지
#define nDO_2F_FCU_SST_1					nDO, 2, 1		// 2층 A동 FCU 기동/정지
#define nDO_2F_FCU_SST_2					nDO, 2, 2		// 2층 B동 FCU 기동/정지
#define nDO_3F_FCU_SST_1					nDO, 2, 3		// 3층 A동 FCU 기동/정지
#define nDO_3F_FCU_SST_2					nDO, 2, 4		// 3층 B동 FCU 기동/정지
#define nDO_4F_FCU_SST_1					nDO, 2, 5		// 4층 A동 FCU 기동/정지
#define nDO_4F_FCU_SST_2					nDO, 2, 6		// 4층 B동 FCU 기동/정지
#define nDO_AL_Buzz							nDO, 2, 7		// 통합 경보

//////////////////////////////////////////////////////////////////////////////////////////// Bd 정의 /////////////////////////

#define nSB_MC_FAN_SC_AUTO				nSB, 0, 0		// 기계실 FAN 스케줄 자동/수동
#define nSB_PW_FAN_SC_AUTO				nSB, 0, 1		// 전기실 FAN 스케줄 자동/수동
#define nSB_PIT_FAN_SC_AUTO				nSB, 0, 2		// PIT 배기 FAN 스케줄 자동/수동
#define nSB_1F_FCU_SC_AUTO_1			nSB, 0, 3		// 1층 A동 FCU 스케줄 자동/수동
#define nSB_1F_FCU_VALVE_AUTO_1			nSB, 0, 4		// 1층 A동 FCU 밸브 온도값 제어 자동/수동
#define nSB_1F_FCU_SC_AUTO_2			nSB, 0, 5		// 1층 B동 FCU 스케줄 자동/수동
#define nSB_1F_FCU_VALVE_AUTO_2			nSB, 0, 6		// 1층 B동 FCU 밸브 온도값 제어 자동/수동
#define nSB_2F_FCU_SC_AUTO_1			nSB, 0, 7		// 2층 A동 FCU 스케줄 자동/수동

#define nSB_2F_FCU_VALVE_AUTO_1			nSB, 1, 0		// 2층 A동 FCU 밸브 온도값 제어 자동/수동
#define nSB_2F_FCU_SC_AUTO_2			nSB, 1, 1		// 2층 B동 FCU 스케줄 자동/수동
#define nSB_2F_FCU_VALVE_AUTO_2			nSB, 1, 2		// 2층 B동 FCU 밸브 온도값 제어 자동/수동
#define nSB_3F_FCU_SC_AUTO_1			nSB, 1, 3		// 3층 A동 FCU 스케줄 자동/수동
#define nSB_3F_FCU_VALVE_AUTO_1			nSB, 1, 4		// 3층 A동 FCU 밸브 온도값 제어 자동/수동
#define nSB_3F_FCU_SC_AUTO_2			nSB, 1, 5		// 3층 B동 FCU 스케줄 자동/수동
#define nSB_3F_FCU_VALVE_AUTO_2			nSB, 1, 6		// 3층 B동 FCU 밸브 온도값 제어 자동/수동
#define nSB_4F_FCU_SC_AUTO_1			nSB, 1, 7		// 4층 A동 FCU 스케줄 자동/수동

#define nSB_4F_FCU_VALVE_AUTO_1			nSB, 2, 0		// 4층 A동 FCU 밸브 온도값 제어 자동/수동
#define nSB_4F_FCU_SC_AUTO_2			nSB, 2, 1		// 4층 B동 FCU 스케줄 자동/수동
#define nSB_4F_FCU_VALVE_AUTO_2			nSB, 2, 2		// 4층 B동 FCU 밸브 온도값 제어 자동/수동
#define nSB_HOT_BO_SC_AUTO				nSB, 2, 3		// 급탕 보일러 스케줄 자동/수동
#define nSB_HOT_CV_PUMP_TEMP_AUTO		nSB, 2, 4		// 대류펌프 온도값 자동/수동
#define nSB_HEATING_BO_SC_AUTO_1		nSB, 2, 5		// 난방보일러 -1 스케줄 자동/수동
#define nSB_HEATING_BO_SC_AUTO_2		nSB, 2, 6		// 난방보일러 -2 스케줄 자동/수동
#define nSB_HEATING_CY_PUMP_SC_AUTO		nSB, 2, 7		// 난방 순환펌프  스케줄 자동/수동

#define nSB_HOT_CY_PUMP_TEMP_AUTO		nSB, 3, 0		// 급탕 순환 펌프 온도값 자동/수동

////////////

#define nBD_MC_FAN_SC_AUTO				nBD, 0, 0		// 기계실 FAN 스케줄 자동/수동
#define nBD_PW_FAN_SC_AUTO				nBD, 0, 1		// 전기실 FAN 스케줄 자동/수동
#define nBD_PIT_FAN_SC_AUTO				nBD, 0, 2		// PIT 배기 FAN 스케줄 자동/수동
#define nBD_1F_FCU_SC_AUTO_1			nBD, 0, 3		// 1층 A동 FCU 스케줄 자동/수동
#define nBD_1F_FCU_VALVE_AUTO_1			nBD, 0, 4		// 1층 A동 FCU 밸브 온도값 제어 자동/수동
#define nBD_1F_FCU_SC_AUTO_2			nBD, 0, 5		// 1층 B동 FCU 스케줄 자동/수동
#define nBD_1F_FCU_VALVE_AUTO_2			nBD, 0, 6		// 1층 B동 FCU 밸브 온도값 제어 자동/수동
#define nBD_2F_FCU_SC_AUTO_1			nBD, 0, 7		// 2층 A동 FCU 스케줄 자동/수동

#define nBD_2F_FCU_VALVE_AUTO_1			nBD, 1, 0		// 2층 A동 FCU 밸브 온도값 제어 자동/수동
#define nBD_2F_FCU_SC_AUTO_2			nBD, 1, 1		// 2층 B동 FCU 스케줄 자동/수동
#define nBD_2F_FCU_VALVE_AUTO_2			nBD, 1, 2		// 2층 B동 FCU 밸브 온도값 제어 자동/수동
#define nBD_3F_FCU_SC_AUTO_1			nBD, 1, 3		// 3층 A동 FCU 스케줄 자동/수동
#define nBD_3F_FCU_VALVE_AUTO_1			nBD, 1, 4		// 3층 A동 FCU 밸브 온도값 제어 자동/수동
#define nBD_3F_FCU_SC_AUTO_2			nBD, 1, 5		// 3층 B동 FCU 스케줄 자동/수동
#define nBD_3F_FCU_VALVE_AUTO_2			nBD, 1, 6		// 3층 B동 FCU 밸브 온도값 제어 자동/수동
#define nBD_4F_FCU_SC_AUTO_1			nBD, 1, 7		// 4층 A동 FCU 스케줄 자동/수동

#define nBD_4F_FCU_VALVE_AUTO_1			nBD, 2, 0		// 4층 A동 FCU 밸브 온도값 제어 자동/수동
#define nBD_4F_FCU_SC_AUTO_2			nBD, 2, 1		// 4층 B동 FCU 스케줄 자동/수동
#define nBD_4F_FCU_VALVE_AUTO_2			nBD, 2, 2		// 4층 B동 FCU 밸브 온도값 제어 자동/수동
#define nBD_HOT_BO_SC_AUTO				nBD, 2, 3		// 급탕 보일러 스케줄 자동/수동
#define nBD_HOT_CV_PUMP_TEMP_AUTO		nBD, 2, 4		// 대류펌프 온도값 자동/수동
#define nBD_HEATING_BO_SC_AUTO_1		nBD, 2, 5		// 난방보일러 -1 스케줄 자동/수동
#define nBD_HEATING_BO_SC_AUTO_2		nBD, 2, 6		// 난방보일러 -2 스케줄 자동/수동
#define nBD_HEATING_CY_PUMP_SC_AUTO		nBD, 2, 7		// 난방 순환펌프  스케줄 자동/수동

#define nBD_HOT_CY_PUMP_TEMP_AUTO		nBD, 3, 0		// 급탕 순환 펌프 온도값 자동/수동





//////////////////////////////////////////////////////////////////////////////////////////// Ai 정의 /////////////////////////
#define nAI_WT_Lv						nAI, 0, 0		// 저수조 수위 
#define nAI_OIL_Lv						nAI, 0, 1		// 경유탱크 유위
#define nAI_OUTSIDE_TEMP				nAI, 0, 2		// 외기 온도
#define nAI_OUTSIDE_HUM					nAI, 0, 3		// 외기 습도
#define nAI_HOT_IN_TEMP					nAI, 0, 4		// 급탕 공급온도
#define nAI_HOT_OUT_TEMP				nAI, 0, 5		// 급탕 환수온도
#define nAI_HEATING_IN_TEMP_1			nAI, 0, 6		// 난방 공급온도-1
#define nAI_HEATING_OUT_TEMP_1			nAI, 0, 7		// 난방 환수온도-1

#define nAI_HEATING_IN_TEMP_2			nAI, 1, 0		// 난방 공급온도 -2
#define nAI_HEATING_OUT_TEMP_2			nAI, 1, 1		// 난방 환수온도 -2
#define nAI_1F_IN_TEMP_1				nAI, 1, 2		// 1층 A동 실내온도
#define nAI_2F_IN_TEMP_1				nAI, 1, 3		// 2층 A동 실내온도
#define nAI_3F_IN_TEMP_1				nAI, 1, 4		// 3층 A동 실내온도
#define nAI_4F_IN_TEMP_1				nAI, 1, 5		// 4층 A동 실내온도
#define nAI_1F_IN_TEMP_2				nAI, 1, 6		// 1층 B동 실내온도
#define nAI_2F_IN_TEMP_2				nAI, 1, 7		// 2층 B동 실내온도

#define nAI_3F_IN_TEMP_2				nAI, 2, 0		// 3층 B동 실내온도
#define nAI_4F_IN_TEMP_2				nAI, 2, 1		// 4층 B동 실내온도


//////////////////////////////////////////////////////////////////////////////////////////// Ao 정의 /////////////////////////
#define nAO_1F_FCU_VALVE_1				nAO, 0, 0		// 1층 A동 FCU 냉/난방 밸브
#define nAO_2F_FCU_VALVE_1				nAO, 0, 1		// 2층 A동 FCU 냉/난방 밸브
#define nAO_3F_FCU_VALVE_1				nAO, 0, 2		// 3층 A동 FCU 냉/난방 밸브
#define nAO_4F_FCU_VALVE_1				nAO, 0, 3		// 4층 A동 FCU 냉/난방 밸브
#define nAO_1F_FCU_VALVE_2				nAO, 0, 4		// 1층 B동 FCU 냉/난방 밸브
#define nAO_2F_FCU_VALVE_2				nAO, 0, 5		// 2층 B동 FCU 냉/난방 밸브
#define nAO_3F_FCU_VALVE_2				nAO, 0, 6		// 3층 B동 FCU 냉/난방 밸브
#define nAO_4F_FCU_VALVE_2				nAO, 0, 7		// 4층 B동 FCU 냉/난방 밸브

#define nAO1_0				nAO, 1, 0		// 
#define nAO1_1				nAO, 1, 1		//
#define nAO1_2				nAO, 1, 2		//
#define nAO1_3				nAO, 1, 3		//
#define nAO1_4				nAO, 1, 4		//
#define nAO1_5				nAO, 1, 5		//
#define nAO1_6				nAO, 1, 6		//
#define nAO1_7				nAO, 1, 7		//
//////////////////////////////////////////////////////////////////////////////////////////// Ad 정의 /////////////////////////

#define nSW_1F_FCU_VALVE_VAL_1				nSW, 0, 0	// 1층 A동 냉/난방 밸브 온도 설정값	
#define nSW_2F_FCU_VALVE_VAL_1				nSW, 0, 1	// 2층 A동 냉/난방 밸브 온도 설정값	
#define nSW_3F_FCU_VALVE_VAL_1				nSW, 0, 2	// 3층 A동 냉/난방 밸브 온도 설정값	
#define nSW_4F_FCU_VALVE_VAL_1				nSW, 0, 3	// 4층 A동 냉/난방 밸브 온도 설정값
#define nSW_1F_FCU_VALVE_VAL_2				nSW, 0, 4	// 1층 B동 냉/난방 밸브 온도 설정값	
#define nSW_2F_FCU_VALVE_VAL_2				nSW, 0, 5	// 2층 B동 냉/난방 밸브 온도 설정값	
#define nSW_3F_FCU_VALVE_VAL_2				nSW, 0, 6	// 3층 B동 냉/난방 밸브 온도 설정값	
#define nSW_4F_FCU_VALVE_VAL_2				nSW, 0, 7	// 4층 B동 냉/난방 밸브 온도 설정값
#define nSW_HOT_CV_PUMP_On_VAL				nSW, 0, 8	// 급탕 대류펌프 기동값	
#define nSW_HOT_CV_PUMP_Off_VAL				nSW, 0, 9	// 급탕 대류펌프 정지값	
#define nSW_HOT_CY_PUMP_On_VAL				nSW, 0, 10	// 급탕 순환펌프 기동값	
#define nSW_HOT_CY_PUMP_Off_VAL				nSW, 0, 11	// 급탕 순환펌프 정지값	
#define nSW_LOGIC_TITLE_1				nSW, 0, 12	// 로직 페이지 1 제목 설정값	
#define nSW0_13				nSW, 0, 13	//	
#define nSW0_14				nSW, 0, 14	//	
#define nSW0_15				nSW, 0, 15	//

#define nAD_WT_Lv_IMG						nAD, 0, 0	// 저수조 수위 이미지값	
#define nAD_1F_FCU_VALVE_VAL_1				nAD, 0, 1	// 1층 A동 냉/난방 밸브 온도 설정값	
#define nAD_2F_FCU_VALVE_VAL_1				nAD, 0, 2	// 2층 A동 냉/난방 밸브 온도 설정값	
#define nAD_3F_FCU_VALVE_VAL_1				nAD, 0, 3	// 3층 A동 냉/난방 밸브 온도 설정값	
#define nAD_4F_FCU_VALVE_VAL_1				nAD, 0, 4	// 4층 A동 냉/난방 밸브 온도 설정값
#define nAD_1F_FCU_VALVE_VAL_2				nAD, 0, 5	// 1층 B동 냉/난방 밸브 온도 설정값	
#define nAD_2F_FCU_VALVE_VAL_2				nAD, 0, 6	// 2층 B동 냉/난방 밸브 온도 설정값	
#define nAD_3F_FCU_VALVE_VAL_2				nAD, 0, 7	// 3층 B동 냉/난방 밸브 온도 설정값	
#define nAD_4F_FCU_VALVE_VAL_2				nAD, 0, 8	// 4층 B동 냉/난방 밸브 온도 설정값
#define nAD_HOT_CV_PUMP_On_VAL				nAD, 0, 9	// 급탕 대류펌프 기동값	
#define nAD_HOT_CV_PUMP_Off_VAL				nAD, 0, 10	// 급탕 대류펌프 정지값	
#define nAD_HOT_CY_PUMP_On_VAL				nAD, 0, 11	// 급탕 순환펌프 기동값	
#define nAD_HOT_CY_PUMP_Off_VAL				nAD, 0, 12	// 급탕 순환펌프 정지값	
#define nAD_LOGIC_TITLE_1				nAD, 0, 13	// 로직 페이지 1 제목 표시값	
#define nAD0_14				nAD, 0, 14	//	
#define nAD0_15				nAD, 0, 15	//

//////////////////////////////////////////////////////////////////////////////////////////// Schedule 정의 ///////////////////

#define nSC_MC_FAN		nSC, 0, 1		// 기계실 FAN  

#define nSC_PW_FAN		nSC, 0, 2		// 전기실 FAN

#define nSC_PIT_FAN		nSC, 0, 3		// PIT 배기 FAN 

#define nSC_1F_FCU_1	nSC, 0, 4		// 1층 A동 FCU  

#define nSC_1F_FCU_2	nSC, 0, 5		// 1층 B동 FCU  

#define nSC_2F_FCU_1	nSC, 0, 6		// 2층 A동 FCU  

#define nSC_2F_FCU_2	nSC, 0, 7		// 2층 B동 FCU  

#define nSC_3F_FCU_1	nSC, 0, 8		// 3층 A동 FCU  

#define nSC_3F_FCU_2	nSC, 0, 9		// 3층 B동 FCU  

#define nSC_4F_FCU_1	nSC, 0, 10		// 4층 A동 FCU  

#define nSC_4F_FCU_2	nSC, 0, 11		// 4층 B동 FCU  

#define nSC_HOT_BO		nSC, 0, 12     // 급탕 보일러 

#define nSC_HEATINEG_BO_1		nSC, 0, 13 // 난방 보일러 -1

#define nSC_HEATINEG_BO_2		nSC, 0, 14 // 난방 보일러 -2

#define nSC_HEATINEG_CY_PUMP	nSC, 0, 15 // 난방 순환펌프

////////////////////////////////////////////////////////////////////////////////////////////

#define nALM_WT_HI              nALM, 0, 1 // 저수조 고수위 경보 
#define nALM_WT_LOW             nALM, 0, 2 // 저수조 저수위 경보
#define nALM_BP		            nALM, 0, 3 // 부스터 펌프 경보
#define nALM_MC_DR_HI           nALM, 0, 4 // 기계실 배수 고수위 경보
#define nALM_PIT_DR_HI_1        nALM, 0, 5 // PIT -1 배수 고수위 경보
#define nALM_PIT_DR_HI_2	    nALM, 0, 6 // PIT -2 배수 고수위 경보
#define nALM_PIT_DR_HI_3        nALM, 0, 7 // PIT -3 배수 고수위 경보
#define nALM_PIT_DR_HI_4        nALM, 0, 8 // PIT -4 배수 고수위 경보
#define nALM_PIT_DR_HI_5        nALM, 0, 9 // PIT -5 배수 고수위 경보
#define nALM_HOT_BO             nALM, 0, 10 // 급탕 보일러 경보
#define nALM_HEATING_BO_1       nALM, 0, 11 // 난방 보일러 -1 경보
#define nALM_HEATING_BO_2       nALM, 0, 12 // 난방 보일러 -2 경보


//////////////////////////////////////////////// 넘겨주기 함수/////////////////////////////////////

void PASS_AD( int nMemSel1, int nCard1, int nBitOffset1, int nMemSel2, int nCard2, int nBitOffset2 ) // AD != SW AD값 SW로 넘김
{
	if( GetF(nMemSel1, nCard1, nBitOffset1) !=GetF(nMemSel2, nCard2, nBitOffset2) )
	{
		SetF( nMemSel2, nCard2, nBitOffset2, GetF(nMemSel1, nCard1, nBitOffset1) );
	}

	return ;
}

void PASS_BD( int nMemSel1, int nCard1, int nBitOffset1, int nMemSel2, int nCard2, int nBitOffset2 )   // BD != SB BD갑 SB로 넘김
{
	if( GetB(nMemSel1, nCard1, nBitOffset1) !=GetB(nMemSel2, nCard2, nBitOffset2) )
	{
		SetB( nMemSel2, nCard2, nBitOffset2, GetB(nMemSel1, nCard1, nBitOffset1) );
	}

	return ;
}

void PASS_SW( int nMemSel1, int nCard1, int nBitOffset1, int nMemSel2, int nCard2, int nBitOffset2, int csv_data1, int csv_data2 )   // AD값 SW로 넘김
{

	SetF( nMemSel1, nCard1, nBitOffset1, GetF(nMemSel2, nCard2, nBitOffset2) );

	SetB( nMemSel1, nCard1, nBitOffset1, GetB(nMemSel2, nCard2, nBitOffset2) );

	return ;
}

////////////////////////////////////////////이미지 정의////////////////////////////////////////////////

#define nIMG_NOMAL_ALARM			60 // 일반 알람 초기 이미지

#define nIMG_STOP                   62 // 정지/기동 버튼 이미지

#define nIMG_AUTO					64 // 자동/수동 버튼이미지 (수동버튼)

#define nIMG_COOL_HOT_AUTO          66 // 냉/난방 버튼이미지

#define nIMG_On_Off_SST             68 // 온/오프 버튼 이미지

#define nIMG_FAN_STA				70 // 휀 상태 초기 이미지

#define nIMG_BO_STA					77 // 보일러 상태 초기 이미지

#define nIMG_CV_PUMP_STA_1			83 // 대류,순환 펌프 초기 이미지

#define nIMG_CV_PUMP_STA_2			88 // 대류,순환 펌프 초기 이미지( 역)

#define nIMG_CV_PUMP_STA_3			117 // 대류,순환 펌프 초기 이미지( 상)

#define nIMG_BP_STA					93 // 부스터 펌프 초기 이미지

#define nIMG_WATER_TANK_Lv          98 // 지하저수조 수위 이미지 

#define nIMG_WT_Lv_NOMAL_AL		   109 // 큰 수위 경보 노말 이미지

#define nIMG_On_Off_STA			   113 // 온/오프 상태 (녹,적)

#define nIMG_Buzz_On_Off_STA	   115 // 부저스위치(버튼) 이미지


////////////////////////////////////////////COLOR 정의////////////////////////////////////////////////


#define rgbLAMP_BACK				RGB( 0,   0, 0)
#define rgbLAMP_TEXT				RGB( 0, 255, 0)

#define rgbBTN_BACK					RGB( 255, 255, 0)
#define rgbBTN_TEXT					RGB(   0,   0, 0)

#endif	// _POINTSC_H_
