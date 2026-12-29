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
	/// ScaledInt, declared in Beyond, Contact.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Contact.<br/>
	/// </remarks>
	public interface IScaledInt
	{
		/// <remarks>
		/// MultiplicativeModifiers: 'IntModifier[]' in Beyond, Contact.<br/>
		/// Flags: none in Beyond, Contact.<br/>
		/// </remarks>
		IList<IIntModifier> MultiplicativeModifiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdditiveModifiers: 'IntModifier[]' in Beyond, Contact.<br/>
		/// Flags: none in Beyond, Contact.<br/>
		/// </remarks>
		IList<IIntModifier> AdditiveModifiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultValue: 'Int32' in Beyond, Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact.<br/>
		/// Default: 0 in Beyond, Contact.<br/>
		/// </remarks>
		int DefaultValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
