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
	/// GridCellWidgetData, declared in Incom, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IGridCellWidgetData :
		IWSUIWidgetEntityData
	{
		/// <remarks>
		/// EventIds: 'Int32[]' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// </remarks>
		IList<int> EventIds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Properties: 'PropertyChannel[]' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// </remarks>
		IList<IPropertyChannel> Properties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: true in Incom, Walrus.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoTelemetryScopeEnabled: 'Boolean' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: true in Incom, Walrus.<br/>
		/// </remarks>
		bool AutoTelemetryScopeEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TreatEmptyCellAsSibling: 'Boolean' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: true in Walrus.<br/>
		/// </remarks>
		bool TreatEmptyCellAsSibling
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
