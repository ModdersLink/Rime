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
	/// ATBeyondCharacterPreventSlideValueNode, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IATBeyondCharacterPreventSlideValueNode :
		IATValueNode
	{
		/// <remarks>
		/// InputVelocity: 'ATVectorInput' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IATVectorInput? InputVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnlyApplyToHigherGround: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: true in Beyond.<br/>
		/// </remarks>
		bool OnlyApplyToHigherGround
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
