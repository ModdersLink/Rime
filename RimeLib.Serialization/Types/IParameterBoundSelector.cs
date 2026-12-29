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
	/// ParameterBoundSelector, declared in Casablanca, Contact, Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, Incom, Walrus.<br/>
	/// </remarks>
	public interface IParameterBoundSelector :
		IDataContainer
	{
		/// <remarks>
		/// ParameterValue: 'Float32' in Casablanca, Contact, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Incom, Walrus.<br/>
		/// Default: 0.0 in Casablanca, Contact, Incom, Walrus.<br/>
		/// </remarks>
		float ParameterValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Selector: 'MusicSelector' in Casablanca, Contact, Incom, Walrus.<br/>
		/// Flags: none in Casablanca, Contact, Incom, Walrus.<br/>
		/// </remarks>
		IMusicSelector? Selector
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
