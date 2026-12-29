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
	/// AbilityBlockingIntChannelRule, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IAbilityBlockingIntChannelRule :
		IAbilityBlockingChannelRule
	{
		/// <summary>
		/// The type of AbilityBlockingIntChannelRule.Channel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IMotionMachinePublicIntChannelData?: 'MotionMachinePublicIntChannelData' from Glacier.<br/>
		/// ICharacterStatePublicIntChannelData?: 'CharacterStatePublicIntChannelData' from Kingston.<br/>
		/// </remarks>
		public union ChannelUnion(IMotionMachinePublicIntChannelData?, ICharacterStatePublicIntChannelData?);

		/// <remarks>
		/// Channel: 'MotionMachinePublicIntChannelData' in Glacier, 'CharacterStatePublicIntChannelData' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		ChannelUnion Channel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExactBlockValues: 'Int32[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<int> ExactBlockValues
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LesserThanBlockValue: 'Int32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		int LesserThanBlockValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GreaterThanBlockValue: 'Int32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		int GreaterThanBlockValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseLesserThanAllowedValue: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool UseLesserThanAllowedValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseGreaterThanAllowedValue: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool UseGreaterThanAllowedValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
