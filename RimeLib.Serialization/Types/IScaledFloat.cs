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
	/// ScaledFloat, declared in Beyond, Contact.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Contact.<br/>
	/// </remarks>
	public interface IScaledFloat
	{
		/// <remarks>
		/// MultiplicativeModifiers: 'FloatModifier[]' in Beyond, Contact.<br/>
		/// Flags: none in Beyond, Contact.<br/>
		/// </remarks>
		IList<IFloatModifier> MultiplicativeModifiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdditiveModifiers: 'FloatModifier[]' in Beyond, Contact.<br/>
		/// Flags: none in Beyond, Contact.<br/>
		/// </remarks>
		IList<IFloatModifier> AdditiveModifiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultValue: 'Float32' in Beyond, Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact.<br/>
		/// Default: 0.0 in Beyond, Contact.<br/>
		/// </remarks>
		float DefaultValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
