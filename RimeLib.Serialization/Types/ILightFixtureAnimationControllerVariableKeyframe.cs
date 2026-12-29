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
	/// LightFixtureAnimationControllerVariableKeyframe, declared in Beyond, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier.<br/>
	/// </remarks>
	public interface ILightFixtureAnimationControllerVariableKeyframe :
		ILightFixtureAnimationControllerKeyframe
	{
		/// <summary>
		/// The type of LightFixtureAnimationControllerVariableKeyframe.ValueVariable, which differs between games.
		/// </summary>
		/// <remarks>
		/// IEATVariable?: 'EATVariable' from Beyond.<br/>
		/// ILFVariable?: 'LFVariable' from Glacier.<br/>
		/// </remarks>
		public union ValueVariableUnion(IEATVariable?, ILFVariable?);

		/// <remarks>
		/// ValueVariable: 'EATVariable' in Beyond, 'LFVariable' in Glacier.<br/>
		/// Flags: none in Beyond, Glacier.<br/>
		/// </remarks>
		ValueVariableUnion ValueVariable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowBlending: 'Boolean' in Beyond, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Blittable in Glacier.<br/>
		/// Default: false in Beyond, Glacier.<br/>
		/// </remarks>
		bool AllowBlending
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
