///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// BFMaterialDamageTypePropertyData, declared in Casablanca, Glacier, Kingston, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston, Tunguska.<br/>
	/// </remarks>
	public interface IBFMaterialDamageTypePropertyData :
		IPhysicsPropertyRelationPropertyData
	{
		/// <summary>
		/// The type of BFMaterialDamageTypePropertyData.Request, which differs between games.
		/// </summary>
		/// <remarks>
		/// ICharacterStateRequestDataBase?: 'CharacterStateRequestDataBase' from Casablanca, Kingston.<br/>
		/// IMotionMachineRequestDataBase?: 'MotionMachineRequestDataBase' from Glacier.<br/>
		/// </remarks>
		public union RequestUnion(ICharacterStateRequestDataBase?, IMotionMachineRequestDataBase?);

		/// <remarks>
		/// DamageType: 'MaterialDamageType' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		MaterialDamageType DamageType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Request: 'CharacterStateRequestDataBase' in Casablanca, Kingston, 'MotionMachineRequestDataBase' in Glacier.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		RequestUnion Request
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinDamageToTriggerRequest: 'Float32' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Kingston.<br/>
		/// </remarks>
		float MinDamageToTriggerRequest
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerRequestOnFriendlySoldiers: 'Boolean' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Kingston.<br/>
		/// </remarks>
		bool TriggerRequestOnFriendlySoldiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
