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
	/// QuickscopeControlEntityData, declared in Beyond, Casablanca, Excalibur, Glacier, Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Excalibur, Glacier, Incom, Walrus.<br/>
	/// </remarks>
	public interface IQuickscopeControlEntityData :
		IEntityData
	{
		/// <remarks>
		/// SeparationCategory: 'CString' in Beyond, Casablanca, Excalibur, Glacier.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, Excalibur, none in Glacier.<br/>
		/// Default: "" in Beyond, Casablanca, Excalibur, Glacier.<br/>
		/// </remarks>
		string SeparationCategory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SeparationValue: 'CString' in Beyond, Casablanca, Excalibur, Glacier.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, Excalibur, none in Glacier.<br/>
		/// Default: "" in Beyond, Casablanca, Excalibur, Glacier.<br/>
		/// </remarks>
		string SeparationValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ThumbnailWarmupTime: 'Float32' in Beyond, Excalibur, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Blittable in Glacier.<br/>
		/// Default: 3.5 in Beyond, Excalibur, Glacier.<br/>
		/// </remarks>
		float ThumbnailWarmupTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActionType: 'ThumbnailActionType' in Beyond, Excalibur, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Blittable in Glacier.<br/>
		/// Default: 2 in Beyond, Excalibur, Glacier.<br/>
		/// </remarks>
		ThumbnailActionType ActionType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ThumbnailEnabled: 'Boolean' in Beyond, Excalibur, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Blittable in Glacier.<br/>
		/// Default: true in Beyond, Excalibur, Glacier.<br/>
		/// </remarks>
		bool ThumbnailEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in Glacier, Incom, Walrus.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 0 in Glacier, Incom, Walrus.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x2f841713: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool _field_0x2f841713
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Label: 'CString' in Incom, Walrus.<br/>
		/// Flags: LayoutImmutable in Incom, Walrus.<br/>
		/// Default: "" in Incom, Walrus.<br/>
		/// </remarks>
		string Label
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
