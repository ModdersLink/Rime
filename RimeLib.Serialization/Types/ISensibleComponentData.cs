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
	/// SensibleComponentData, declared in Beyond, Contact, Glacier, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, Glacier, Morrison.<br/>
	/// </remarks>
	public interface ISensibleComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// Sensibles: 'SensibleData[]' in Beyond, Contact, Glacier, Morrison.<br/>
		/// Flags: none in Beyond, Contact, Glacier, Morrison.<br/>
		/// </remarks>
		IList<ISensibleData?> Sensibles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsUniversallyKnownSensible: 'Boolean' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: false in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		bool IsUniversallyKnownSensible
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerEntryDependent: 'Boolean' in Beyond, Contact, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison, Blittable in Glacier.<br/>
		/// Default: false in Beyond, Glacier, Morrison, true in Contact.<br/>
		/// </remarks>
		bool PlayerEntryDependent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SensedByDefault: 'Boolean' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: true in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		bool SensedByDefault
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdjustedPositionProvider: 'Vector3Provider' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IVector3Provider? AdjustedPositionProvider
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
