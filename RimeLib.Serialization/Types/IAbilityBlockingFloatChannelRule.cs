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
	/// AbilityBlockingFloatChannelRule, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IAbilityBlockingFloatChannelRule :
		IAbilityBlockingChannelRule
	{
		/// <summary>
		/// The type of AbilityBlockingFloatChannelRule.Channel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IMotionMachinePublicFloatChannelData?: 'MotionMachinePublicFloatChannelData' from Glacier.<br/>
		/// ICharacterStatePublicFloatChannelData?: 'CharacterStatePublicFloatChannelData' from Kingston.<br/>
		/// </remarks>
		public union ChannelUnion(IMotionMachinePublicFloatChannelData?, ICharacterStatePublicFloatChannelData?);

		/// <remarks>
		/// Channel: 'MotionMachinePublicFloatChannelData' in Glacier, 'CharacterStatePublicFloatChannelData' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		ChannelUnion Channel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExactBlockValues: 'Float32[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<float> ExactBlockValues
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LesserThanBlockValue: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float LesserThanBlockValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GreaterThanBlockValue: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float GreaterThanBlockValue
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
