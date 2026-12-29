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
	/// FbxImportGetMetadataResponse, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IFbxImportGetMetadataResponse :
		IDataContainer
	{
		/// <remarks>
		/// RootNode: 'FbxImportNodeMetadata' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Default: { Name: "", Children: null, Path: "", ParentName: "", NodeGuid: "00000000-0000-0000-0000-000000000000", HasError: false, IsMeshNode: false, HasBone: false } in Beyond, Excalibur, FC25, FC26, Kingston, Madden25, { ParentName: "", Name: "", Path: "", Children: null, NodeGuid: "00000000-0000-0000-0000-000000000000", BoundingRadius: 0.0, _field_0x05a76155: false, _field_0x1e9ce52a: false, _field_0xa82433ac: false } in Dingo, { Path: "", Name: "", Children: null, ParentName: "", NodeGuid: "00000000-0000-0000-0000-000000000000", BoundingRadius: 0.0, HasBone: false, IsMeshNode: false, HasError: false } in Dingo_1.0.32.5, { Name: "", Children: null, ParentName: "", Path: "", NodeGuid: "00000000-0000-0000-0000-000000000000", HasBone: false, HasError: false, IsMeshNode: false } in Glacier, { ParentName: "", Children: null, Path: "", Name: "", NodeGuid: "00000000-0000-0000-0000-000000000000", HasError: false, IsMeshNode: false, HasBone: false } in Morrison.<br/>
		/// </remarks>
		IFbxImportNodeMetadata RootNode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SceneNodes: 'Guid[]' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IList<Guid> SceneNodes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ErrorMessage: 'CString' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: "" in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison.<br/>
		/// </remarks>
		string ErrorMessage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Success: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison.<br/>
		/// </remarks>
		bool Success
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
