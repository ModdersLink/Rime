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
	/// HostilityDefinition, declared in Beyond, Contact, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, Morrison.<br/>
	/// </remarks>
	public interface IHostilityDefinition :
		IDataContainer
	{
		/// <summary>
		/// The type of HostilityDefinition.Source, which differs between games.
		/// </summary>
		/// <remarks>
		/// uint: 'UInt32' from Beyond, Morrison.<br/>
		/// int: 'Int32' from Contact.<br/>
		/// </remarks>
		public union SourceUnion(uint, int);

		/// <summary>
		/// The type of HostilityDefinition.Target, which differs between games.
		/// </summary>
		/// <remarks>
		/// uint: 'UInt32' from Beyond, Morrison.<br/>
		/// int: 'Int32' from Contact.<br/>
		/// </remarks>
		public union TargetUnion(uint, int);

		/// <remarks>
		/// Hostility: 'HostilityType' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison.<br/>
		/// Default: 1 in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		HostilityType Hostility
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Source: 'UInt32' in Beyond, Morrison, 'Int32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison.<br/>
		/// Default: 0 in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		SourceUnion Source
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Target: 'UInt32' in Beyond, Morrison, 'Int32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison.<br/>
		/// Default: 0 in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		TargetUnion Target
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
